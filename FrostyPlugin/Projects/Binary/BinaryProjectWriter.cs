using FrostySdk;
using FrostySdk.IO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Frosty.Core.Projects
{
    // Keeps the 1.0.7 on-disk grammar. Counts are known up front in a captured snapshot.
    internal sealed class BinaryProjectWriter : NativeWriter
    {
        private readonly FileSystemManager m_fileSystem;
        private readonly bool m_strictConversion;
        private static readonly UTF8Encoding StrictUtf8 = new UTF8Encoding(false, true);

        internal BinaryProjectWriter(Stream stream, FileSystemManager fileSystem, bool strictConversion)
            : base(stream, leaveOpen: true)
        {
            m_fileSystem = fileSystem;
            m_strictConversion = strictConversion;
        }

        internal void WriteProject(ProjectState project)
        {
            if (string.IsNullOrWhiteSpace(project.Profile))
                throw new InvalidDataException("A game profile is required.");
            if (project.SuperBundles.Count != 0)
                throw new InvalidDataException("New superbundles cannot be represented in .fbproject.");
            if (!string.IsNullOrEmpty(project.Settings.Link))
                throw new InvalidDataException("The mod link cannot be stored in .fbproject.");
            if ((ulong)project.CreatedTicks > (ulong)DateTime.MaxValue.Ticks ||
                (ulong)project.ModifiedTicks > (ulong)DateTime.MaxValue.Ticks)
                throw new InvalidDataException("Invalid project timestamps.");

            var groups = project.Assets.ToLookup(a => a.Kind);
            var ebx = groups["ebx"].ToList();
            var res = groups["res"].ToList();
            var chunks = groups["chunk"].ToList();
            if (ebx.Count + res.Count + chunks.Count != project.Assets.Count)
                throw new InvalidDataException("Unknown asset kind in .fbproject snapshot.");

            var renamed = ebx.Where(a => a.OriginalName != null).ToList();
            Write(SingleFileProjectStorage.Magic);
            Write(renamed.Count == 0 ? 16u : 17u);
            Text(project.Profile, "profile");
            Write(project.CreatedTicks);
            Write(project.ModifiedTicks);
            Write(project.GameVersion);

            var settings = project.Settings;
            if (m_strictConversion && (settings.Icon is { Length: 0 } ||
                Enumerable.Range(0, 4).Any(i => settings.GetScreenshot(i) is { Length: 0 })))
                throw new InvalidDataException("Remove empty image files before converting to .fbproject.");
            Text(settings.Title, "title");
            Text(settings.Author, "author");
            Text(settings.Category, "category");
            Text(settings.Version, "version");
            Text(settings.Description, "description");
            Blob(settings.Icon);
            for (int i = 0; i < 4; i++)
                Blob(settings.GetScreenshot(i));

            Write(0); // reserved superbundle count
            Write(project.Bundles.Count);
            foreach (ProjectBundle bundle in project.Bundles)
            {
                Text(bundle.Name, "bundle name");
                Text(bundle.SuperBundle, "superbundle name");
                Write((int)bundle.Type);
            }

            WriteAdded(ebx);
            WriteAdded(res);
            WriteAdded(chunks);

            if (renamed.Count != 0)
            {
                Write(renamed.Count);
                foreach (ProjectAsset asset in renamed)
                {
                    Write(asset.Id);
                    Text(asset.OriginalName, "original EBX name");
                    Text(asset.Name, "renamed EBX name");
                }
            }

            WriteChanges(ebx);
            WriteChanges(res);
            WriteChanges(chunks);

            Write(project.Sections.Sum(section => section.Count));
            foreach (ProjectSection section in project.Sections)
            {
                byte[] key = StrictUtf8.GetBytes(section.Type + "\0");
                if (section.Count <= 0 || section.Type.Length == 0 || !section.Bytes.AsSpan().StartsWith(key))
                    throw new InvalidDataException($"Invalid custom project section '{section.Type}'.");
                Write(section.Bytes);
            }
        }

        private void WriteAdded(List<ProjectAsset> assets)
        {
            Write(assets.Count(a => a.Added));
            foreach (ProjectAsset asset in assets)
            {
                if (!asset.Added)
                    continue;

                switch (asset.Kind)
                {
                    case "ebx":
                        Text(asset.Name, "added EBX name");
                        Write(asset.Id);
                        break;
                    case "res":
                        Text(asset.Name, "added RES name");
                        Write(asset.Rid);
                        Write(asset.ResType);
                        if (asset.AddedMeta?.Length != 16)
                            throw new InvalidDataException($"Added RES '{asset.Name}' requires 16 bytes of base metadata.");
                        Write(asset.AddedMeta);
                        break;
                    case "chunk":
                        Write(asset.Id);
                        Write(asset.AddedH32);
                        break;
                }
            }
        }

        private void WriteChanges(List<ProjectAsset> assets)
        {
            Write(assets.Count);
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (ProjectAsset asset in assets)
            {
                try
                {
                    if (m_strictConversion || asset.HasData)
                        CheckMetadata(asset);
                    if (asset.RemovedBundles.Count != 0)
                        throw new InvalidDataException("Bundle removals cannot be represented in .fbproject.");
                    if (!names.Add(asset.Name))
                        throw new InvalidDataException("Duplicate asset key.");
                    if (asset.Kind == "chunk")
                        WriteChunk(asset);
                    else
                    {
                        Text(asset.Name, "asset name");
                        Write(asset.Links.Count);
                        foreach (ProjectLink link in asset.Links)
                        {
                            Text(link.Type, "link type");
                            if (link.Type == "chunk")
                                Write(Guid.Parse(link.Name));
                            else
                                Text(link.Name, "link name");
                        }
                        Names(asset.Bundles);
                        Write(asset.HasData);
                        if (asset.HasData)
                        {
                            if (asset.Kind == "ebx")
                                WriteEbx(asset);
                            else
                                WriteRes(asset);
                        }
                    }
                }
                catch (Exception error) when (error is not OutOfMemoryException)
                {
                    throw new InvalidDataException($"Writing {asset.Kind} '{asset.Name}': {error.Message}", error);
                }
            }
        }

        private static void CheckMetadata(ProjectAsset asset)
        {
            if (asset.CustomDependencies.Count != 0)
                throw new InvalidDataException("Explicit plugin dependency lists cannot be stored in .fbproject.");
            if (asset.ResMeta is { Length: 0 })
                throw new InvalidDataException("An empty RES metadata buffer is indistinguishable from absent metadata in .fbproject.");
            // In v16/17 the size field exists only for modified RES. CHUNK's
            // LogicalSize is distinct from the size consumed by FrostyModWriter.
            if (asset.OriginalSize != 0 && (asset.Kind != "res" || !asset.HasData))
                throw new InvalidDataException("Nonzero originalSize cannot be stored for this asset in .fbproject.");
            if (asset.Kind != "chunk" && asset.SuperBundles.Count != 0)
                throw new InvalidDataException("Only CHUNK records support superbundle membership in .fbproject.");
            if (!asset.HasData && (asset.Transient || !string.IsNullOrEmpty(asset.UserData) ||
                asset.Hash != Sha1.Zero || asset.ResMeta != null || asset.LogicalOffset != 0 || asset.LogicalSize != 0 ||
                asset.RangeStart != 0 || asset.RangeEnd != 0 || !asset.AddToChunkBundle))
                throw new InvalidDataException("Payload metadata cannot be stored on an unmodified .fbproject record.");
        }

        private void WriteEbx(ProjectAsset asset)
        {
            Write(asset.Transient);
            Text(asset.UserData, "user data");
            Write(asset.Custom);
            if (asset.Custom)
            {
                if (asset.Data == null || asset.Graph != null)
                    throw new InvalidDataException("Expected a single custom EBX modification envelope.");
                Blob(asset.Data);
                return;
            }
            if (asset.Graph == null || asset.Data != null || !asset.Graph.IsValid)
                throw new InvalidDataException("Expected an EBX graph with a root object.");

            using var stream = new MemoryStream();
            var flags = EbxWriteFlags.IncludeTransient | EbxWriteFlags.PreserveProjectOrder;
            if (m_strictConversion)
                flags |= EbxWriteFlags.DoNotSort;
            using var writer = EbxBaseWriter.CreateProjectWriter(stream, flags, leaveOpen: true);
            writer.WriteAsset(asset.Graph);

            if (m_strictConversion)
            {
                EbxAsset roundTrip = BinaryProjectReader.DecodeGraph(stream.ToArray(), m_fileSystem);
                BinaryGraphVerifier.Verify(asset.Graph, roundTrip, writer.WrittenObjects);
            }
            Write(checked((int)stream.Length));
            stream.WriteTo(BaseStream);
        }

        private void WriteRes(ProjectAsset asset)
        {
            if ((asset.Hash == Sha1.Zero) != asset.Custom || asset.Data == null || asset.Graph != null)
                throw new InvalidDataException("RES data and SHA-1 disagree about custom handler encoding.");
            Write(asset.Hash);
            Write(asset.OriginalSize);
            Blob(asset.ResMeta);
            Text(asset.UserData, "user data");
            Blob(asset.Data);
        }

        private void WriteChunk(ProjectAsset asset)
        {
            if (asset.Links.Count > 0 || asset.Custom || asset.Graph != null)
                throw new InvalidDataException("CHUNK links and custom payloads cannot be stored in .fbproject.");
            Write(asset.Id);
            Names(asset.Bundles);
            Names(asset.SuperBundles);
            Write(asset.FirstMip);
            Write(asset.H32);
            Write(asset.HasData);
            if (!asset.HasData)
                return;

            Write(asset.Hash);
            Write(asset.LogicalOffset);
            Write(asset.LogicalSize);
            Write(asset.RangeStart);
            Write(asset.RangeEnd);
            Write(asset.AddToChunkBundle);
            Text(asset.UserData, "user data");
            Blob(asset.Data);
        }

        private void Names(List<string> names)
        {
            Write(names.Count);
            foreach (string name in names)
                Text(name, "bundle name");
        }

        private void Text(string value, string field)
        {
            if (value == null || value.Contains('\0') || StrictUtf8.GetByteCount(value) > BinaryProjectReader.MaxStringBytes)
                throw new InvalidDataException($"Invalid or oversized {field}.");
            if (m_strictConversion && !System.Text.Ascii.IsValid(value))
                throw new InvalidDataException($"The original .fbproject reader cannot preserve non-ASCII text in {field}.");
            WriteNullTerminatedString(value);
        }

        private void Blob(byte[] data)
        {
            Write(data?.Length ?? 0);
            if (data != null)
                Write(data);
        }
    }
}
