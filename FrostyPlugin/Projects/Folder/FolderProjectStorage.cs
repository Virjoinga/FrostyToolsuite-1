using Frosty.Core.Mod;
using FrostySdk;
using FrostySdk.Managers.Entries;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;
using static Frosty.Core.Projects.ProjectPathMap;

namespace Frosty.Core.Projects
{
    internal sealed class FolderProjectStorage : IProjectStorage
    {
        private const string Format = "frosty-folder";
        private const string Settings = "ModSettings/settings.yaml";
        private const string Bundles = "Bundles/changes.yaml";
        private const string Sidecar = ".meta.yaml";
        private string m_root;
        private Dictionary<string, string> m_baseline;
        private IReadOnlyDictionary<string, string> m_graphDigests;
        private Dictionary<string, FolderSaveTransaction.FileStamp> m_stamps;
        private long m_modifiedTicks;

        private static Dictionary<string, FolderSaveTransaction.FileStamp> NewStamps() =>
            new(StringComparer.OrdinalIgnoreCase);

        private bool IsOpenRoot(ProjectPathMap paths) =>
            m_baseline != null && string.Equals(paths.Root, m_root,
                OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);

        private static string AssetStem(ProjectAsset a) => a.Kind switch
        {
            "ebx" => Stem("EBX", a.Name),
            "res" => Stem("RES", a.Name),
            "chunk" when a.Id.ToString() == a.Name => "CHUNK/" + a.Name,
            _ => throw new InvalidDataException($"Invalid kind or id: {a.Kind} '{a.Name}'.")
        };

        private static string PayloadExtension(ProjectAsset a) => a.Custom ? ".bin" : "." + a.Kind;
        private static string SectionStem(int index, string type)
        {
            if (index >= 1_000_000)
                throw new InvalidDataException("Too many custom project sections.");
            // Place the ordinal outside the escaped name, including for very long handler keys.
            const string root = "CustomAssets";
            string name = Stem(root, type)[(root.Length + 1)..];
            return $"{root}/{index:D6}-{name}";
        }

        private static void ValidateSection(ProjectSection section)
        {
            if (section.Count <= 0 || string.IsNullOrWhiteSpace(section.Type) || section.Type.Contains('\0') ||
                !section.Bytes.AsSpan().StartsWith(Encoding.UTF8.GetBytes(section.Type + "\0")))
                throw new InvalidDataException($"Invalid plugin section '{section.Type}'.");
        }

        private static byte[] ReadFile(ProjectPathMap paths, string key, bool metadata) =>
            ReadFile(paths, key, metadata, out _);

        private static byte[] ReadFile(ProjectPathMap paths, string key, bool metadata, out FileInfo file)
        {
            // Exists refreshes the length and write time before the content is read.
            file = new FileInfo(paths.Resolve(key));
            if (!file.Exists)
                throw new FileNotFoundException($"Missing project file '{file.FullName}'.", file.FullName);
            long limit = metadata ? ProjectMetadata.MaxBytes :
                key.EndsWith(".yaml", StringComparison.OrdinalIgnoreCase) ? 256 * 1024 * 1024 : Array.MaxLength;
            if (file.Length > limit)
                throw new InvalidDataException($"Project file too large: {file.FullName}");
            return File.ReadAllBytes(file.FullName);
        }

        private static ProjectState Header(ProjectMetadata yaml)
        {
            if (yaml.Text("format") != Format || yaml.Number<int>("schema") != 1)
                throw new InvalidDataException("Expected frosty-folder schema 1.");
            var state = new ProjectState
            {
                Profile = yaml.Text("profile"),
                GameVersion = yaml.Number<uint>("gameHead"),
                CreatedTicks = yaml.Number<long>("createdTicks"),
                ModifiedTicks = yaml.Number<long>("modifiedTicks")
            };
            if (string.IsNullOrWhiteSpace(state.Profile))
                throw new InvalidDataException("Expected a game profile.");
            _ = new DateTime(state.CreatedTicks);
            _ = new DateTime(state.ModifiedTicks);
            yaml.Finish();
            return state;
        }

        private static ProjectPathMap Locate(string path)
        {
            var paths = new ProjectPathMap(path);
            if (!File.Exists(paths.Resolve(Manifest)) && !File.Exists(paths.Resolve(FolderSaveTransaction.Journal)))
                throw new FileNotFoundException($"Missing folder project manifest '{path}'.", path);
            return paths;
        }

        public string Probe(string path)
        {
            var paths = Locate(path);
            using var tx = new FolderSaveTransaction(paths, null);
            try
            {
                return Header(ProjectMetadata.Parse(ReadFile(paths, Manifest, true))).Profile;
            }
            catch (Exception ex) when (ex is InvalidDataException or ArgumentOutOfRangeException)
            {
                // A malformed manifest prevents profile selection. Check the remaining documents
                // without constructing any SDK objects, under the same folder lock.
                ReadDocuments(paths, null, ex);
                throw;
            }
        }

        private static InvalidDataException FileError(ProjectPathMap paths, string key, Exception error) =>
            new($"Could not load {Path.GetFullPath(key, paths.Root)}. {error.Message}", error);

        internal void CheckForExternalChanges(string path)
        {
            var paths = new ProjectPathMap(path);
            if (!IsOpenRoot(paths))
                throw new IOException("Reopen the folder project to check its current contents.");
            using var tx = new FolderSaveTransaction(paths, m_baseline, null, m_stamps);
            tx.CheckInventory();
        }

        public ProjectState Read(string path)
        {
            var paths = Locate(path);
            var hashes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var stamps = NewStamps();
            using var tx = new FolderSaveTransaction(paths, hashes, null, stamps);
            // ReadDocuments consumes every listed file and records its digest and fingerprint, so a
            // second inventory pass is unnecessary. The next save verifies the files again.
            var state = ReadDocuments(paths, hashes, stamps: stamps);
            m_root = paths.Root;
            m_modifiedTicks = state.ModifiedTicks;
            m_baseline = hashes;
            m_graphDigests = null;
            m_stamps = stamps;
            return state;
        }

        // Bind to an existing folder, such as a recovery snapshot, whose contents the next Write
        // replaces. Only the manifest is parsed. Other files are hashed but not decoded.
        internal void ReadBaseline(string path)
        {
            var paths = Locate(path);
            var hashes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var stamps = NewStamps();
            using var tx = new FolderSaveTransaction(paths, hashes, null, stamps);
            var header = Header(ProjectMetadata.Parse(ReadFile(paths, Manifest, true)));
            tx.Scan();
            m_root = paths.Root;
            m_modifiedTicks = header.ModifiedTicks;
            m_baseline = hashes;
            m_graphDigests = null;
            m_stamps = stamps;
        }

        // Contents of a listed file, or the error from reading it, prepared in parallel.
        private sealed class Loaded
        {
            public byte[] Bytes;
            public string Hash;
            public Exception Error;
        }

        private static Loaded Load(string key, FileInfo file, bool hash)
        {
            var loaded = new Loaded();
            try
            {
                // Check the limit before reading, as the sequential reader did.
                long limit = !key.EndsWith(".yaml", StringComparison.OrdinalIgnoreCase) ? Array.MaxLength :
                    IsMetadataDocument(key) ? ProjectMetadata.MaxBytes : 256 * 1024 * 1024;
                if (file.Length > limit)
                    throw new InvalidDataException($"Project file too large: {file.FullName}");
                loaded.Bytes = File.ReadAllBytes(file.FullName);
                if (hash)
                    loaded.Hash = Digest(loaded.Bytes);
            }
            catch (Exception ex)
            {
                // Rethrown unchanged when the file is taken, so callers see the same exception
                // type as a sequential read and never an AggregateException from Parallel.For.
                loaded.Error = ex;
            }
            return loaded;
        }

        // A decoded document, or the error from decoding it, prepared in parallel.
        private sealed class Parsed
        {
            public object Value;
            public Exception Error;
        }

        private static T Result<T>(Parsed parsed)
        {
            if (parsed.Error != null)
                ExceptionDispatchInfo.Throw(parsed.Error);
            return (T)parsed.Value;
        }

        private static bool IsMetadataDocument(string key) =>
            !key.StartsWith("EBX/", StringComparison.Ordinal) || key.EndsWith(Sidecar, StringComparison.OrdinalIgnoreCase);

        private static ProjectState ReadDocuments(ProjectPathMap paths, Dictionary<string, string> hashes,
            Exception manifestFailure = null, Dictionary<string, FolderSaveTransaction.FileStamp> stamps = null)
        {
            // One directory listing serves the whole read and supplies each file's fingerprint.
            var listing = new Dictionary<string, FileInfo>(StringComparer.OrdinalIgnoreCase);
            foreach (var (key, info) in paths.FileInfos())
                if (!listing.TryAdd(key, info))
                    throw new InvalidDataException($"Duplicate file path '{key}'.");
            var inventory = new HashSet<string>(listing.Keys, StringComparer.OrdinalIgnoreCase);
            var contents = new Dictionary<string, Loaded>(StringComparer.OrdinalIgnoreCase);

            // Reading thousands of small files is dominated by per-file latency, so read in parallel.
            void Prefetch(IEnumerable<string> keys)
            {
                string[] pending = keys.Where(k => !contents.ContainsKey(k)).ToArray();
                var loaded = new Loaded[pending.Length];
                Parallel.For(0, pending.Length, i => loaded[i] = Load(pending[i], listing[pending[i]], hashes != null));
                for (int i = 0; i < pending.Length; i++)
                    contents.Add(pending[i], loaded[i]);
            }
            Prefetch(listing.Keys.Where(k => k.EndsWith(".yaml", StringComparison.OrdinalIgnoreCase)));

            var errors = new List<InvalidDataException>();
            var graphs = new Dictionary<string, ProjectAsset>(StringComparer.OrdinalIgnoreCase);
            var payloads = new List<Action>();
            string missing = null;
            ProjectState state = null;

            byte[] Take(string key, bool metadata = false, string expected = null)
            {
                if (!inventory.TryGetValue(key, out string physical) || !inventory.Remove(key))
                    throw new InvalidDataException($"Missing or duplicate project file '{key}'.");
                FileInfo file = listing[physical];
                if (!contents.Remove(physical, out Loaded item))
                    item = Load(physical, file, hashes != null);
                if (item.Error != null)
                    ExceptionDispatchInfo.Throw(item.Error);
                if (metadata && item.Bytes.Length > ProjectMetadata.MaxBytes)
                    throw new InvalidDataException($"Project file too large: {file.FullName}");
                if (hashes != null)
                {
                    string hash = item.Hash ?? Digest(item.Bytes);
                    if (expected != null && hash != expected)
                        throw new InvalidDataException($"Checksum mismatch for '{physical}'. Restore the file or fetch its Git LFS content.");
                    hashes.Add(physical, hash);
                    if (stamps != null)
                        stamps[physical] = FolderSaveTransaction.Stamp(file, hash);
                }
                return item.Bytes;
            }

            // Take each document in order, then decode the batch in parallel. Errors are reported
            // later in key order, exactly as a sequential read would report them.
            Dictionary<string, Parsed> ParseAll(string[] keys, Func<string, byte[], object> decode)
            {
                var results = new Parsed[keys.Length];
                var bytes = new byte[keys.Length][];
                for (int i = 0; i < keys.Length; i++)
                {
                    results[i] = new Parsed();
                    try { bytes[i] = Take(keys[i], IsMetadataDocument(keys[i])); }
                    catch (Exception ex) { results[i].Error = ex; }
                }
                // Start the largest documents first so one big graph does not finish alone at the end.
                // YAML parsing allocates heavily and YamlDotNet shares a locked buffer pool, so more
                // threads than this gave no further gain in measurements.
                int[] order = Enumerable.Range(0, keys.Length)
                    .OrderByDescending(i => bytes[i]?.Length ?? 0).ToArray();
                var options = new ParallelOptions { MaxDegreeOfParallelism = Math.Min(Environment.ProcessorCount, 4) };
                Parallel.ForEach(Partitioner.Create(order, EnumerablePartitionerOptions.NoBuffering), options, i =>
                {
                    if (results[i].Error != null)
                        return;
                    try { results[i].Value = decode(keys[i], bytes[i]); }
                    catch (Exception ex) { results[i].Error = ex; }
                    bytes[i] = null;
                });
                var map = new Dictionary<string, Parsed>(keys.Length, StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < keys.Length; i++)
                    map.Add(keys[i], results[i]);
                return map;
            }

            void Guard(string key, Action read)
            {
                try { read(); }
                catch (Exception ex) when (ex is InvalidDataException or FormatException or ArgumentException
                    or OverflowException or IOException or UnauthorizedAccessException)
                {
                    errors.Add(FileError(paths, key, ex));
                }
            }

            // Isolate failures per document. Never install partial state or mistake a missing
            // companion file for another YAML error.
            void Visit(string key, Action read)
            {
                if (!inventory.Contains(key))
                {
                    missing ??= key;
                    return;
                }
                Guard(key, read);
            }

            if (manifestFailure != null)
            {
                inventory.Remove(Manifest);
                errors.Add(FileError(paths, Manifest, manifestFailure));
            }
            else
                Visit(Manifest, () => state = Header(ProjectMetadata.Parse(Take(Manifest, true))));

            bool hasHeader = state != null;
            state ??= new ProjectState();
            Visit(Settings, () =>
            {
                var settings = ProjectMetadata.Parse(Take(Settings, true));
                void Image(string name, Action<byte[]> set)
                {
                    if (settings.Optional(name) is string digest)
                        payloads.Add(() => set(Take("ModSettings/" + name + ".bin", expected: digest)));
                }
                state.Settings = new ModSettings
                {
                    Title = settings.Text("title"),
                    Author = settings.Text("author"),
                    Category = settings.Text("category"),
                    SelectedCategory = settings.Number<int>("selectedCategory"),
                    Version = settings.Text("version"),
                    Description = settings.Text("description"),
                    Link = settings.Text("link")
                };
                Image("icon", bytes => state.Settings.Icon = bytes);
                for (int i = 0; i < 4; i++)
                {
                    int slot = i;
                    Image("screenshot" + slot, bytes => state.Settings.SetScreenshot(slot, bytes));
                }
                settings.Finish();
            });

            Visit(Bundles, () =>
            {
                var bundles = ProjectMetadata.Parse(Take(Bundles, true));
                state.SuperBundles = bundles.List("superBundles");
                var parents = bundles.List("parents");
                var types = bundles.List("types");
                var names = bundles.List("names");
                if (parents.Count != names.Count || types.Count != names.Count)
                    throw new InvalidDataException("Bundle name, type and parent lists must have equal length.");
                for (int i = 0; i < names.Count; i++)
                {
                    var type = Enum.Parse<BundleType>(types[i]);
                    if (!Enum.IsDefined(type))
                        throw new InvalidDataException($"Unknown bundle type '{types[i]}'.");
                    state.Bundles.Add(new ProjectBundle(names[i], parents[i], type));
                }
                bundles.Finish();
            });

            int sectionIndex = 0;
            string[] sidecars = inventory.Where(k => k.EndsWith(Sidecar, StringComparison.Ordinal)).Order(StringComparer.Ordinal).ToArray();
            var parsedSidecars = ParseAll(sidecars, (_, bytes) => ProjectMetadata.Parse(bytes));
            foreach (string key in sidecars)
            {
                // Count the physical slot even when an earlier section fails to parse.
                int index = key.StartsWith("CustomAssets/", StringComparison.Ordinal) ? sectionIndex++ : -1;
                Guard(key, () =>
                {
                    var meta = Result<ProjectMetadata>(parsedSidecars[key]);
                    string stem = key[..^Sidecar.Length];
                    if (index >= 0)
                    {
                        string type = meta.Text("type");
                        if (!string.Equals(stem, SectionStem(index, type), StringComparison.OrdinalIgnoreCase))
                            throw new InvalidDataException("Missing or misnamed handler section.");
                        uint version = meta.Number<uint>("version");
                        int count = meta.Number<int>("count");
                        string digest = meta.Text("sha256");
                        payloads.Add(() =>
                        {
                            var section = new ProjectSection(type, version, Take(stem + ".bin", expected: digest), count);
                            ValidateSection(section);
                            state.Sections.Add(section);
                        });
                    }
                    else
                    {
                        var asset = ReadAsset(meta);
                        if (!string.Equals(stem, AssetStem(asset), StringComparison.OrdinalIgnoreCase))
                            throw new InvalidDataException($"Expected '{AssetStem(asset)}{Sidecar}' for {asset.Name}.");
                        string payload = meta.Text("payload");
                        switch (payload)
                        {
                            case "graph" when asset.Kind == "ebx":
                                graphs.Add(stem + ".yaml", asset);
                                break;
                            case "custom":
                            case "binary" when asset.Kind != "ebx":
                                asset.Custom = payload == "custom";
                                if (asset.Custom)
                                    foreach (string dependency in meta.OptionalList("customDependencies"))
                                        asset.CustomDependencies.Add(Guid.ParseExact(dependency, "D"));
                                string digest = meta.Text("sha256");
                                payloads.Add(() =>
                                {
                                    asset.Data = Take(stem + PayloadExtension(asset), expected: digest);
                                    Validate(asset);
                                });
                                break;
                            case "none":
                                Validate(asset);
                                break;
                            default:
                                throw new InvalidDataException($"Unsupported payload for {asset.Kind}.");
                        }
                        state.Assets.Add(asset);
                    }
                    meta.Finish();
                });
            }

            // Discover graphs independently so a broken sidecar cannot hide a broken graph.
            string unpaired = null;
            string[] documents = inventory.Where(k => k.EndsWith(".yaml", StringComparison.OrdinalIgnoreCase)).Order(StringComparer.Ordinal).ToArray();
            var parsedDocuments = ParseAll(documents, (key, bytes) =>
            {
                if (IsMetadataDocument(key))
                    return ProjectMetadata.Parse(bytes);
                if (!hasHeader)
                {
                    ProjectEbxYaml.ValidateDocument(bytes);
                    return null;
                }
                return ProjectEbxYaml.Read(bytes);
            });
            foreach (string key in documents)
            {
                Guard(key, () =>
                {
                    if (!graphs.Remove(key, out var asset))
                        unpaired ??= key;
                    if (Result<object>(parsedDocuments[key]) is FrostySdk.IO.EbxAsset graph && asset != null)
                    {
                        asset.Graph = graph;
                        Validate(asset);
                    }
                });
            }

            if (errors.Count == 1)
                throw errors[0];
            if (errors.Count > 1)
                throw new InvalidDataException($"{errors.Count} YAML files failed validation. See the editor log for the file paths and errors.",
                    new AggregateException(errors));

            missing ??= graphs.Keys.FirstOrDefault();
            if (missing != null)
                throw new InvalidDataException($"Missing project file '{missing}'.");
            if (unpaired != null)
                throw new InvalidDataException($"Unpaired project file '{unpaired}'.");

            Prefetch(inventory);
            foreach (var load in payloads)
                load();
            state.Settings.ClearDirtyFlag();
            if (inventory.Count > 0)
                throw new InvalidDataException($"Unpaired project file '{inventory.First()}'.");
            return state;
        }

        private static void Validate(ProjectAsset a)
        {
            if (a.UserData == null || a.Links.Any(l => string.IsNullOrEmpty(l.Type) || l.Type.Contains(':') || string.IsNullOrEmpty(l.Name)))
                throw new InvalidDataException($"Invalid metadata for {a.Name}.");
            if ((a.Graph != null && (a.Graph.FileGuid != a.Id || a.Kind != "ebx" || a.Data != null)) ||
                (a.Custom && (a.Data == null || a.Kind == "chunk")) ||
                (a.Kind == "ebx" && a.Data != null && !a.Custom) ||
                (a.Added && a.Kind == "res" && a.AddedMeta?.Length != 16))
                throw new InvalidDataException($"Inconsistent payload, GUID or metadata for {a.Name}.");
        }

        private static ProjectAsset ReadAsset(ProjectMetadata meta)
        {
            var a = new ProjectAsset
            {
                Kind = meta.Text("kind"),
                Name = meta.Text("name"),
                Added = meta.Flag("added"),
                UserData = meta.Text("userData"),
                Bundles = meta.List("bundles"),
                RemovedBundles = meta.List("removedBundles"),
                Dirty = false
            };
            foreach (string link in meta.List("links"))
            {
                int index = link.IndexOf(':');
                if (index < 1 || index == link.Length - 1)
                    throw new InvalidDataException($"Expected type:name in link '{link}'.");
                a.Links.Add(new ProjectLink(link[..index], link[(index + 1)..]));
            }
            if (a.Kind != "res")
                a.Id = meta.Number<Guid>("id");
            if (a.Kind != "ebx")
            {
                byte[] sha = Convert.FromHexString(meta.Text("sha1"));
                if (sha.Length != 20)
                    throw new InvalidDataException("Expected a 20-byte SHA1.");
                a.Hash = new Sha1(sha);
                a.OriginalSize = meta.Number<long>("originalSize");
            }
            switch (a.Kind)
            {
                case "ebx":
                    a.OriginalName = meta.Optional("originalName");
                    a.Transient = meta.Flag("transientOnly");
                    break;
                case "res":
                    a.ResType = meta.Number<uint>("resType");
                    a.Rid = meta.Number<ulong>("rid");
                    if (meta.Optional("addedMeta") is string original)
                        a.AddedMeta = Convert.FromHexString(original);
                    if (meta.Optional("resMeta") is string modified)
                        a.ResMeta = Convert.FromHexString(modified);
                    break;
                case "chunk":
                    a.SuperBundles = meta.List("superBundles");
                    a.H32 = meta.Number<int>("h32");
                    a.AddedH32 = meta.Number<int>("addedH32");
                    a.FirstMip = meta.Number<int>("firstMip");
                    a.LogicalOffset = meta.Number<uint>("logicalOffset");
                    a.LogicalSize = meta.Number<uint>("logicalSize");
                    a.RangeStart = meta.Number<uint>("rangeStart");
                    a.RangeEnd = meta.Number<uint>("rangeEnd");
                    a.AddToChunkBundle = meta.Flag("addToChunkBundle");
                    break;
            }
            return a;
        }

        private static ProjectMetadata AssetMetadata(ProjectAsset a)
        {
            var meta = new ProjectMetadata();
            meta.Add("kind", a.Kind);
            meta.Add("name", a.Name);
            meta.Add("added", a.Added);
            meta.Add("userData", a.UserData);
            meta.Add("bundles", a.Bundles);
            meta.Add("removedBundles", a.RemovedBundles);
            meta.Add("links", a.Links.Select(l => l.Type + ":" + l.Name));
            if (a.Kind != "res")
                meta.Add("id", a.Id);
            if (a.Kind != "ebx")
            {
                meta.Add("sha1", a.Hash.ToString());
                meta.Add("originalSize", a.OriginalSize);
            }
            switch (a.Kind)
            {
                case "ebx":
                    if (a.OriginalName != null)
                        meta.Add("originalName", a.OriginalName);
                    meta.Add("transientOnly", a.Transient);
                    break;
                case "res":
                    meta.Add("resType", a.ResType);
                    meta.Add("rid", a.Rid);
                    if (a.AddedMeta != null)
                        meta.Add("addedMeta", Convert.ToHexString(a.AddedMeta));
                    if (a.ResMeta != null)
                        meta.Add("resMeta", Convert.ToHexString(a.ResMeta));
                    break;
                case "chunk":
                    meta.Add("superBundles", a.SuperBundles);
                    meta.Add("h32", a.H32);
                    meta.Add("addedH32", a.AddedH32);
                    meta.Add("firstMip", a.FirstMip);
                    meta.Add("logicalOffset", a.LogicalOffset);
                    meta.Add("logicalSize", a.LogicalSize);
                    meta.Add("rangeStart", a.RangeStart);
                    meta.Add("rangeEnd", a.RangeEnd);
                    meta.Add("addToChunkBundle", a.AddToChunkBundle);
                    break;
            }
            return meta;
        }

        public void Write(string path, ProjectState state, bool saveAs) => Write(path, state, saveAs, false);

        // incremental: the caller guarantees that this storage holds the baseline of the live
        // session's last load or save, and that asset dirty flags were cleared only by that
        // operation. Clean EBX graphs then keep their files without being serialized again.
        internal void Write(string path, ProjectState state, bool saveAs, bool incremental)
        {
            var paths = new ProjectPathMap(path);
            bool existing = IsOpenRoot(paths);
            incremental &= existing && !saveAs;
            var baseline = existing ? m_baseline : new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var stamps = existing && m_stamps != null ? m_stamps : NewStamps();
            using var tx = new FolderSaveTransaction(paths, baseline, existing ? m_graphDigests : null, stamps);
            if (!existing && File.Exists(paths.Resolve(Manifest)))
                throw new IOException($"A project already exists at '{path}'. Select a different folder.");
            tx.CheckInventory();

            var manifest = new ProjectMetadata();
            manifest.Add("format", Format);
            manifest.Add("schema", 1);
            manifest.Add("profile", state.Profile);
            manifest.Add("gameHead", state.GameVersion);
            manifest.Add("createdTicks", state.CreatedTicks);
            manifest.Add("modifiedTicks", existing && !saveAs ? m_modifiedTicks : state.ModifiedTicks);
            byte[] header = manifest.Encode();
            var validated = Header(ProjectMetadata.Parse(header));
            tx.Put(Manifest, header);

            var settings = new ProjectMetadata();
            var mod = state.Settings;
            settings.Add("title", mod.Title);
            settings.Add("author", mod.Author);
            settings.Add("version", mod.Version);
            settings.Add("category", mod.Category);
            settings.Add("selectedCategory", mod.SelectedCategory);
            settings.Add("description", mod.Description);
            settings.Add("link", mod.Link);
            void Image(string name, byte[] image)
            {
                if (image != null)
                    settings.Add(name, tx.Put("ModSettings/" + name + ".bin", image));
            }
            Image("icon", mod.Icon);
            for (int i = 0; i < 4; i++)
                Image("screenshot" + i, mod.GetScreenshot(i));
            tx.Put(Settings, settings.Encode());

            if (state.Bundles.Any(b => !Enum.IsDefined(b.Type)))
                throw new InvalidDataException("Unknown bundle type in project.");
            var bundles = new ProjectMetadata();
            bundles.Add("superBundles", state.SuperBundles);
            bundles.Add("names", state.Bundles.Select(b => b.Name));
            bundles.Add("parents", state.Bundles.Select(b => b.SuperBundle));
            bundles.Add("types", state.Bundles.Select(b => b.Type.ToString()));
            tx.Put(Bundles, bundles.Encode());

            int order = 0;
            foreach (ProjectSection section in state.Sections)
            {
                ValidateSection(section);
                string stem = SectionStem(order++, section.Type);
                var meta = new ProjectMetadata();
                meta.Add("type", section.Type);
                meta.Add("version", section.Version);
                meta.Add("count", section.Count);
                meta.Add("sha256", tx.Put(stem + ".bin", section.Bytes));
                tx.Put(stem + Sidecar, meta.Encode());
            }

            foreach (var asset in state.Assets)
            {
                try
                {
                    Validate(asset);
                    string stem = AssetStem(asset);
                    var meta = AssetMetadata(asset);
                    if (asset.Graph != null)
                    {
                        meta.Add("payload", "graph");
                        // Serializing every graph dominates save time on large projects. On an
                        // ordinary save of the open project, keep clean graphs as they are on disk.
                        // An edit made in place without marking the asset dirty is not detected.
                        if (!incremental || asset.Dirty || tx.Keep(stem + ".yaml") == null)
                            tx.Put(stem + ".yaml", ProjectEbxYaml.Write(asset.Graph));
                    }
                    else if (asset.Data != null)
                    {
                        meta.Add("payload", asset.Custom ? "custom" : "binary");
                        if (asset.CustomDependencies.Count != 0)
                            meta.Add("customDependencies", asset.CustomDependencies.Select(id => id.ToString("D")));
                        meta.Add("sha256", tx.Put(stem + PayloadExtension(asset), asset.Data));
                    }
                    else
                    {
                        meta.Add("payload", "none");
                    }
                    tx.Put(stem + Sidecar, meta.Encode());
                }
                catch (Exception ex)
                {
                    throw new IOException($"Could not save {asset.Kind} '{asset.Name}': {ex.Message}", ex);
                }
            }

            if (!existing)
            {
                CreateGitFile(paths.Resolve(".gitignore"), "/.frosty/\n!project.yaml\n" +
                    "!/EBX/\n!/EBX/**\n!/RES/\n!/RES/**\n!/CHUNK/\n!/CHUNK/**\n" +
                    "!/CustomAssets/\n!/CustomAssets/**\n!/ModSettings/\n!/ModSettings/**\n!/Bundles/\n!/Bundles/**\n");
                CreateGitFile(paths.Resolve(".gitattributes"), "*.yaml text eol=lf\n*.res binary\n*.chunk binary\n*.bin binary\n");
            }
            tx.Commit();
            m_modifiedTicks = validated.ModifiedTicks;
            m_root = paths.Root;
            m_baseline = tx.Next;
            m_graphDigests = tx.NextGraphDigests;
            m_stamps = stamps;
        }

        private static void CreateGitFile(string path, string content)
        {
            if (!File.Exists(path))
            {
                using var file = new FileStream(path, FileMode.CreateNew, FileAccess.Write);
                file.Write(Encoding.UTF8.GetBytes(content));
            }
        }
    }
}
