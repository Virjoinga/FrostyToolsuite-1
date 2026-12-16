using Frosty.Hash;
using FrostySdk;
using FrostySdk.IO;
using FrostySdk.Managers.Entries;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Frosty.Core.Projects
{
    // DB projects predate the binary section grammar. Decode without touching the live asset manager.
    internal static class LegacyProjectReader
    {
        // DbReader assumes lengths from a trusted game database. Check each boundary first:
        // it allocates byte arrays from their prefixes and recursively descends into containers.
        internal static void CheckDocument(Stream stream)
        {
            using var input = new BinaryReader(stream, Encoding.UTF8, leaveOpen: true);

            void CheckValue(int depth, long limit, bool anonymous)
            {
                if (depth > 64 || stream.Position >= limit)
                    throw new InvalidDataException("Invalid DB nesting or length.");
                byte tag = input.ReadByte();
                if (((tag & 0x80) != 0) != anonymous || (depth == 0 && tag != 0x82))
                    throw new InvalidDataException("Unexpected DB key or header.");
                if (!anonymous)
                {
                    long start = stream.Position;
                    while (input.ReadByte() != 0)
                        if (stream.Position >= limit || stream.Position - start > BinaryProjectReader.MaxStringBytes)
                            throw new InvalidDataException("Unterminated DB key.");
                }

                // Tag values follow FrostySdk.IO.DbType (internal to FrostySdk).
                int type = tag & 0x1F;
                if (type is 1 or 2)
                {
                    long size = input.Read7BitEncodedInt64();
                    if (size <= 0 || size > limit - stream.Position)
                        throw new InvalidDataException("Invalid DB container length.");
                    long end = stream.Position + size - 1;
                    while (stream.Position < end)
                        CheckValue(depth + 1, end, type == 1);
                    if (stream.Position != end || input.ReadByte() != 0)
                        throw new InvalidDataException("Missing DB container terminator.");
                    return;
                }
                if (type == 6)
                {
                    if (stream.Position >= limit || input.ReadByte() > 1)
                        throw new InvalidDataException("Invalid DB boolean.");
                    return;
                }
                int length = type switch
                {
                    7 or 19 => input.Read7BitEncodedInt(),
                    8 or 11 => 4,
                    9 or 12 => 8,
                    15 => 16,
                    16 => 20,
                    _ => throw new InvalidDataException($"Unknown DB type {type}.")
                };
                if (length < 0 || length > limit - stream.Position || length > Array.MaxLength ||
                    (type == 7 && length > BinaryProjectReader.MaxStringBytes))
                    throw new InvalidDataException($"Invalid DB field length {length}.");
                stream.Position += length;
            }

            CheckValue(0, stream.Length, true);
            if (stream.Position != stream.Length)
                throw new InvalidDataException("Trailing bytes after DB project.");
        }

        private static DbObject Document(string path)
        {
            using var stream = File.OpenRead(path);
            try
            {
                CheckDocument(stream);
                stream.Position = 0;
                using var reader = new DbReader(stream, null);
                DbObject doc = reader.ReadDbObject();
                if (doc == null || !doc.HasValue("version") || doc.GetValue<uint>("version") > 17 ||
                    reader.Position != reader.Length)
                    throw new InvalidDataException("Unsupported or incomplete DB project.");
                return doc;
            }
            catch (Exception error) when (error is EndOfStreamException or InvalidDataException or FormatException
                or OverflowException or ArgumentException or InvalidCastException)
            {
                throw new InvalidDataException($"Cannot read DB project '{path}': {error.Message}", error);
            }
        }

        private static string Profile(DbObject doc)
        {
            string profile = doc.GetValue("gameProfile", ProfilesLibrary.ProfileName);
            if (string.IsNullOrWhiteSpace(profile))
                throw new InvalidDataException("Open the game profile before loading a DB project without a profile.");
            return profile;
        }

        public static string Probe(string path) => Profile(Document(path));
        private static DbObject List(DbObject parent, string name) => parent?.GetValue<DbObject>(name) ?? DbObject.CreateList();

        private static uint Unsigned(DbObject obj, string key) => obj.GetRawValue(key) is int value
            ? unchecked((uint)value) : obj.GetValue<uint>(key);

        private static List<ProjectLink> Links(DbObject obj, uint version)
        {
            var links = new List<ProjectLink>();
            void Add(string kind, object id)
            {
                string name = id?.ToString();
                if (string.IsNullOrWhiteSpace(kind) || string.IsNullOrWhiteSpace(name) ||
                    (kind == "chunk" && !Guid.TryParse(name, out _)))
                    throw new InvalidDataException($"Invalid DB asset link '{kind}/{name}'.");
                links.Add(new ProjectLink(kind, name));
            }
            if (version == 2)
            {
                string kind = obj.GetValue<string>("linkedAssetType");
                if (kind is "res" or "chunk")
                    Add(kind, obj.GetRawValue("linkedAssetId"));
                else if (!string.IsNullOrEmpty(kind))
                    throw new InvalidDataException($"Unsupported v2 asset link '{kind}'.");
            }
            else
                foreach (DbObject link in List(obj, "linkedAssets"))
                    Add(link.GetValue<string>("type"), link.GetRawValue("id"));
            return links;
        }

        public static ProjectState Read(string path, FileSystemManager fs)
        {
            try
            {
                return Decode(Document(path), fs);
            }
            catch (Exception error) when (error is not OutOfMemoryException)
            {
                throw new InvalidDataException($"Unable to load DB project '{path}': {error.Message}", error);
            }
        }

        private static ProjectState Decode(DbObject doc, FileSystemManager fs)
        {
            uint version = doc.GetValue<uint>("version");
            var state = new ProjectState
            {
                Profile = Profile(doc),
                CreatedTicks = doc.GetValue<long>("creationDate"), ModifiedTicks = doc.GetValue<long>("modifiedDate"),
                GameVersion = Unsigned(doc, "gameVersion")
            };
            _ = new DateTime(state.CreatedTicks);
            _ = new DateTime(state.ModifiedTicks);
            var settings = doc.GetValue<DbObject>("modSettings");
            if (settings != null)
            {
                state.Settings.Title = settings.GetValue("title", "");
                state.Settings.Author = settings.GetValue("author", "");
                state.Settings.Description = settings.GetValue("description", "");
                state.Settings.Version = settings.GetValue("version", "");
                state.Settings.Category = settings.GetValue("category", "");
                state.Settings.Icon = settings.GetValue<byte[]>("icon");
                for (int i = 0; i < 4; i++)
                    state.Settings.SetScreenshot(i, settings.GetValue<byte[]>("screenshot" + (i + 1)));
                state.Settings.ClearDirtyFlag();
            }

            DbObject added = doc.GetValue<DbObject>("added");
            DbObject changes = doc.GetValue<DbObject>("modified") ?? doc;
            foreach (DbObject sb in List(added, "superbundles"))
                state.SuperBundles.Add(sb.GetValue<string>("name"));
            foreach (DbObject bundle in List(added, "bundles"))
                state.Bundles.Add(new ProjectBundle(bundle.GetValue<string>("name"), bundle.GetValue<string>("superbundle"),
                    (BundleType)bundle.GetValue<int>("type")));

            foreach (string kind in new[] { "ebx", "res", "chunk" })
            {
                string group = kind == "chunk" ? "chunks" : kind;
                ProjectAsset Identity(DbObject obj)
                {
                    Guid id = obj.GetValue<Guid>(kind == "chunk" ? "id" : "guid");
                    return new ProjectAsset { Kind = kind, Id = id, Name = kind == "chunk" ? id.ToString() : obj.GetValue<string>("name") };
                }
                var entries = new Dictionary<string, ProjectAsset>(StringComparer.OrdinalIgnoreCase);
                foreach (DbObject obj in List(added, group))
                {
                    var a = Identity(obj);
                    a.Added = true;
                    a.AddedH32 = obj.GetValue<int>("H32");
                    a.ResType = unchecked((uint)obj.GetValue<int>("resType"));
                    a.Rid = unchecked((ulong)obj.GetValue<long>("resRid"));
                    a.AddedMeta = obj.GetValue<byte[]>("resMeta");
                    entries.Add(a.Name, a);
                }
                var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (DbObject obj in List(changes, group))
                {
                    var key = Identity(obj);
                    if (!seen.Add(key.Name))
                        throw new InvalidDataException($"Duplicate {kind} change '{key.Name}'.");
                    if (!entries.TryGetValue(key.Name, out var asset))
                        entries.Add(key.Name, asset = key);
                    foreach (string name in List(obj, "bundles"))
                        asset.Bundles.Add(name);
                    asset.Links = Links(obj, version);
                    byte[] data = obj.GetValue<byte[]>("data");
                    if (kind == "ebx" && data != null)
                    {
                        if (version < 7)
                        {
                            using var cas = new CasReader(new ProjectInput(data));
                            data = cas.Read();
                            if (cas.Position != cas.Length)
                                throw new InvalidDataException($"Incomplete CAS data for EBX '{asset.Name}'.");
                        }
                        using var ebx = EbxReader.CreateReader(new ProjectInput(data), fs);
                        if (!ebx.IsValid)
                            throw new InvalidDataException($"Invalid DB EBX header for '{asset.Name}'.");
                        asset.Graph = ebx.ReadAsset<EbxAsset>();
                        if (!asset.Graph.IsValid)
                            throw new InvalidDataException($"Missing DB EBX root for '{asset.Name}'.");
                        asset.Transient = obj.HasValue("transient");
                        if (asset.Id == Guid.Empty)
                            asset.Id = asset.Graph.FileGuid;
                    }
                    else if (kind != "ebx")
                    {
                        asset.Data = data;
                        asset.Hash = obj.GetValue<Sha1>("sha1");
                        if (kind == "res")
                        {
                            asset.OriginalSize = obj.GetValue<long>("originalSize");
                            asset.ResMeta = obj.GetValue<byte[]>("meta");
                            if (asset.Added)
                                asset.AddedMeta ??= asset.ResMeta;
                        }
                        else
                        {
                            asset.Added |= version < 6 && obj.GetValue<bool>("added");
                            asset.FirstMip = obj.GetValue("firstMip", -1);
                            asset.H32 = obj.GetValue<int>("h32");
                            asset.LogicalOffset = Unsigned(obj, "logicalOffset");
                            asset.LogicalSize = Unsigned(obj, "logicalSize");
                            asset.RangeStart = Unsigned(obj, "rangeStart");
                            asset.RangeEnd = Unsigned(obj, "rangeEnd");
                            asset.AddToChunkBundle = obj.GetValue("addToChunkBundle", true);
                        }
                    }
                }
                state.Assets.AddRange(entries.Values);
            }
            if (version < 8)
            {
                var chunks = state.Assets.Where(a => a.Kind == "chunk").ToDictionary(a => a.Id);
                foreach (var owner in state.Assets)
                    foreach (var link in owner.Links.Where(l => l.Type == "chunk"))
                        if (chunks.TryGetValue(Guid.Parse(link.Name), out var chunk))
                            chunk.H32 = Fnv1.HashString(owner.Name.ToLowerInvariant());
            }
            DbObject legacy = List(changes, "legacy");
            if (legacy.Count != 0)
            {
                using var writer = new NativeWriter(new MemoryStream());
                writer.WriteNullTerminatedString("legacy");
                writer.Write(legacy.Count);
                foreach (DbObject file in legacy)
                {
                    writer.WriteNullTerminatedString(file.GetValue<string>("name"));
                    var links = Links(file, version);
                    writer.Write(links.Count);
                    foreach (var link in links)
                    {
                        writer.WriteNullTerminatedString(link.Type);
                        if (link.Type == "chunk")
                            writer.Write(Guid.Parse(link.Name));
                        else
                            writer.WriteNullTerminatedString(link.Name);
                    }
                    writer.Write(file.GetValue<Guid>("chunkId"));
                    foreach (var key in new[] { "offset", "compressedOffset", "compressedSize", "size" })
                        writer.Write(file.GetValue<long>(key));
                }
                state.Sections.Add(new ProjectSection("legacy", version, writer.ToByteArray()));
            }
            return state;
        }
    }
}
