using Frosty.Core.Mod;
using FrostySdk;
using FrostySdk.IO;
using FrostySdk.Managers.Entries;
using System;
using System.Buffers;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Frosty.Core.Projects
{
    // BinaryReader throws on short primitive reads. The SDK's NativeReader allows partial reads.
    internal sealed class BinaryProjectReader : BinaryReader
    {
        internal const int MaxStringBytes = 16 * 1024 * 1024;
        private static readonly UTF8Encoding StrictUtf8 = new UTF8Encoding(false, true);
        private readonly ArrayBufferWriter<byte> m_buffer = new();
        private uint m_version;

        internal BinaryProjectReader(Stream stream) : base(stream, Encoding.UTF8, leaveOpen: true) { }

        internal string ReadProfile()
        {
            if (BaseStream.Length < sizeof(ulong) || ReadUInt64() != SingleFileProjectStorage.Magic)
                return null;

            m_version = ReadUInt32();
            if (m_version < 9 || m_version > 17)
                throw new InvalidDataException($"Unsupported .fbproject version {m_version}.");
            string profile = ReadText();
            if (string.IsNullOrWhiteSpace(profile))
                throw new InvalidDataException("Missing game profile.");
            return profile;
        }

        internal ProjectState ReadProject(FileSystemManager fileSystem)
        {
            var state = new ProjectState
            {
                Profile = ReadProfile() ?? throw new InvalidDataException("Missing .fbproject signature."),
                CreatedTicks = ReadTicks(),
                ModifiedTicks = ReadTicks(),
                GameVersion = ReadUInt32()
            };
            ModSettings settings = state.Settings;
            settings.Title = ReadText();
            settings.Author = ReadText();
            settings.Category = ReadText();
            settings.Version = ReadText();
            settings.Description = ReadText();
            settings.Icon = ReadOptionalBlob();
            for (int i = 0; i < 4; i++)
                settings.SetScreenshot(i, ReadOptionalBlob());
            settings.ClearDirtyFlag();

            if (ReadInt32() != 0)
                throw new InvalidDataException("Unexpected reserved superbundle count.");
            for (int count = ReadCount(6); count > 0; count--)
                state.Bundles.Add(new ProjectBundle(ReadText(), ReadText(), (BundleType)ReadInt32()));

            // Added identities and v17 renames precede all payloads, which appear in their own order.
            var ebx = ReadAdded("ebx");
            var res = ReadAdded("res");
            var chunks = ReadAdded("chunk");
            if (m_version >= 17)
            {
                for (int count = ReadCount(18); count > 0; count--)
                {
                    Guid id = ReadId();
                    string original = ReadText();
                    string name = ReadText();
                    if (!ebx.TryGetValue(name, out ProjectAsset asset))
                    {
                        asset = new ProjectAsset { Kind = "ebx", Name = name, Id = id };
                        ebx.Add(name, asset);
                    }
                    if (asset.Id != id || asset.OriginalName != null)
                        throw new InvalidDataException($"Conflicting EBX rename '{name}' ({id}).");
                    asset.OriginalName = original;
                }
            }

            ReadChanges(state, "ebx", ebx, fileSystem);
            ReadChanges(state, "res", res, fileSystem);
            ReadChanges(state, "chunk", chunks, fileSystem);

            // Legacy handlers share a cursor and have no generic length prefix. Retain the entire
            // tail until the registered handlers can consume it in the correct game context.
            int sections = ReadCount(1);
            if (sections != 0)
            {
                long start = BaseStream.Position;
                string firstType = ReadText();
                if (firstType.Length == 0)
                    throw new InvalidDataException("Missing custom section key.");
                BaseStream.Position = start;
                byte[] payload = ReadExact(checked((int)(BaseStream.Length - start)));
                if (m_version < 12 && firstType == "legacy")
                {
                    // v11 sometimes counted a nonexistent second handler. Ignore only its
                    // null padding, never silently discard another plugin's nonempty body.
                    using var input = new ProjectInput(payload, StrictUtf8.GetByteCount(firstType) + 1);
                    ProjectSections.Index(firstType, input);
                    if (input.Position < input.Length)
                    {
                        int end = checked((int)(payload.Length - (input.Length - input.Position)));
                        if (payload.AsSpan(end).ContainsAnyExcept((byte)0))
                            throw new InvalidDataException("Unexpected data after historical legacy handler.");
                        Array.Resize(ref payload, end);
                    }
                }
                state.Sections.Add(new ProjectSection(firstType, m_version, payload, m_version < 12 ? 1 : sections));
            }
            else if (BaseStream.Position != BaseStream.Length)
                throw new InvalidDataException("Unexpected trailing bytes after project sections.");

            return state;
        }

        private Dictionary<string, ProjectAsset> ReadAdded(string kind)
        {
            var known = new Dictionary<string, ProjectAsset>(StringComparer.OrdinalIgnoreCase);
            for (int count = ReadCount(17); count > 0; count--)
            {
                var asset = new ProjectAsset { Kind = kind, Added = true };
                switch (kind)
                {
                    case "ebx":
                        asset.Name = ReadText();
                        asset.Id = ReadId();
                        break;
                    case "res":
                        asset.Name = ReadText();
                        asset.Rid = ReadUInt64();
                        asset.ResType = ReadUInt32();
                        asset.AddedMeta = ReadExact(16);
                        break;
                    case "chunk":
                        asset.Id = ReadId();
                        asset.Name = asset.Id.ToString();
                        asset.AddedH32 = ReadInt32();
                        break;
                }
                if (!known.TryAdd(asset.Name, asset))
                    throw new InvalidDataException($"Duplicate added {kind} '{asset.Name}'.");
            }
            return known;
        }

        private void ReadChanges(ProjectState state, string kind, Dictionary<string, ProjectAsset> known, FileSystemManager fileSystem)
        {
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int count = ReadCount(6); count > 0; count--)
            {
                Guid id = kind == "chunk" ? ReadId() : Guid.Empty;
                string name = kind == "chunk" ? id.ToString() : ReadText();
                if (!seen.Add(name))
                    throw new InvalidDataException($"Duplicate {kind} modification '{name}'.");
                if (!known.Remove(name, out ProjectAsset asset))
                    asset = new ProjectAsset { Kind = kind, Name = name, Id = id };
                try
                {
                    if (kind == "chunk")
                        ReadChunk(asset);
                    else
                    {
                        for (int n = ReadCount(2); n > 0; n--)
                        {
                            string type = ReadText();
                            asset.Links.Add(new ProjectLink(type, type == "chunk" ? ReadId().ToString() : ReadText()));
                        }

                        if (m_version >= 13)
                            ReadNames(asset.Bundles);
                        if (ReadFlag())
                        {
                            if (kind == "ebx")
                                ReadEbx(asset, fileSystem);
                            else
                                ReadRes(asset);
                        }
                    }
                    state.Assets.Add(asset);
                }
                catch (Exception error) when (error is not OutOfMemoryException)
                {
                    throw new InvalidDataException($"Reading {kind} '{name}': {error.Message}", error);
                }
            }
            foreach (ProjectAsset asset in known.Values)
                state.Assets.Add(asset);
        }

        private void ReadEbx(ProjectAsset asset, FileSystemManager fileSystem)
        {
            asset.Transient = ReadFlag();
            ReadUserData(asset);
            asset.Custom = m_version >= 13 && ReadFlag();
            byte[] data = ReadBlob();
            if (asset.Custom)
            {
                asset.Data = data;
                return;
            }

            asset.Graph = DecodeGraph(data, fileSystem);
            if (asset.Id == Guid.Empty)
                asset.Id = asset.Graph.FileGuid;
        }

        internal static EbxAsset DecodeGraph(byte[] data, FileSystemManager fileSystem)
        {
            using var stream = new ProjectInput(data);
            using var reader = EbxReader.CreateProjectReader(stream, fileSystem);
            if (!reader.IsValid)
                throw new InvalidDataException("Invalid project EBX header.");
            EbxAsset graph = reader.ReadAsset<EbxAsset>();
            if (!graph.IsValid)
                throw new InvalidDataException("Project EBX has no root object.");
            return graph;
        }

        private void ReadRes(ProjectAsset asset)
        {
            asset.Hash = new Sha1(ReadExact(20));
            asset.OriginalSize = ReadInt64();
            asset.ResMeta = ReadOptionalBlob();
            ReadUserData(asset);
            asset.Custom = asset.Hash == Sha1.Zero;
            asset.Data = ReadBlob();
        }

        private void ReadChunk(ProjectAsset asset)
        {
            if (m_version >= 13)
                ReadNames(asset.Bundles);
            if (m_version >= 14)
                ReadNames(asset.SuperBundles);
            if (m_version >= 16)
            {
                asset.FirstMip = ReadInt32();
                asset.H32 = ReadInt32();
            }
            if (m_version >= 13 && !ReadFlag())
                return;

            asset.Hash = new Sha1(ReadExact(20));
            asset.LogicalOffset = ReadUInt32();
            asset.LogicalSize = ReadUInt32();
            asset.RangeStart = ReadUInt32();
            asset.RangeEnd = ReadUInt32();
            if (m_version < 16)
            {
                asset.FirstMip = ReadInt32();
                asset.H32 = ReadInt32();
            }
            asset.AddToChunkBundle = ReadFlag();
            ReadUserData(asset);
            asset.Data = ReadBlob();
        }

        private void ReadUserData(ProjectAsset asset)
        {
            if (m_version >= 12)
                asset.UserData = ReadText();
            if (m_version < 13)
                ReadNames(asset.Bundles);
        }

        private void ReadNames(List<string> names)
        {
            for (int n = ReadCount(1); n > 0; n--)
                names.Add(ReadText());
        }

        private int ReadCount(int minimumSize)
        {
            int count = ReadInt32();
            if (count < 0 || count > (BaseStream.Length - BaseStream.Position) / minimumSize)
                throw new InvalidDataException($"Invalid collection count {count}.");
            return count;
        }

        private long ReadTicks()
        {
            long ticks = ReadInt64();
            if (ticks < DateTime.MinValue.Ticks || ticks > DateTime.MaxValue.Ticks)
                throw new InvalidDataException($"Invalid project timestamp {ticks}.");
            return ticks;
        }

        private bool ReadFlag() => ReadByte() switch
        {
            0 => false,
            1 => true,
            _ => throw new InvalidDataException("Invalid boolean value.")
        };

        private Guid ReadId() => new Guid(ReadExact(16));
        private byte[] ReadBlob() => ReadExact(ReadInt32());
        private byte[] ReadOptionalBlob() => ReadBlob() is { Length: > 0 } bytes ? bytes : null;

        private byte[] ReadExact(int length)
        {
            if (length < 0 || length > Array.MaxLength || length > BaseStream.Length - BaseStream.Position)
                throw new InvalidDataException($"Invalid payload size {length}.");
            byte[] data = GC.AllocateUninitializedArray<byte>(length);
            BaseStream.ReadExactly(data);
            return data;
        }

        private string ReadText()
        {
            m_buffer.ResetWrittenCount();
            byte value;
            while ((value = ReadByte()) != 0)
            {
                if (m_buffer.WrittenCount == MaxStringBytes)
                    throw new InvalidDataException("Unterminated or oversized project string.");
                m_buffer.GetSpan(1)[0] = value;
                m_buffer.Advance(1);
            }
            try
            {
                return StrictUtf8.GetString(m_buffer.WrittenSpan);
            }
            catch (DecoderFallbackException)
            {
                // Before the .NET port, narrow strings could contain single-byte ANSI characters.
                // Preserve the old NativeReader's byte-to-character mapping for those files.
                return Encoding.Latin1.GetString(m_buffer.WrittenSpan);
            }
        }
    }
}
