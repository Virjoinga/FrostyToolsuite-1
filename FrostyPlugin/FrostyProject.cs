using FrostySdk;
using FrostySdk.IO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Frosty.Core.Projects;
using Frosty.Core.Mod;
using Frosty.Core.IO;
using Frosty.Core.Windows;
using FrostySdk.Managers.Entries;

namespace Frosty.Core
{
    public sealed class FrostyProject
    {
        /*
          Project Versions:
            1 - Initial Version
            2 - (Unknown)
            3 - Assets can store multiple linked assets of CHUNK and RES type
            4 - (Unknown)
            5 - (Unknown)
            6 - New texture streaming changes (retroactively fixes old textures)
              - Stores mod details
            7 - Ebx now stored as objects rather than compressed byte streams
            8 - Chunk H32 now stored (retroactively calculate h32 for old projects)
            9 - Changed to a binary format, and added custom action handlers
            10 - TODO
            11 - Merging of defined res files (eg. ShaderBlockDepot)
            12 - Legacy files now use determinstic guids and added user data (retroactively fix old legacy files)
            13 - Merging of defined ebx files
            14 - Can duplicate blueprint bundles
            15 - Adds superbundle ids for toc chunks
            16 - H32 and FirstMip are now stored even if chunk was only added to bundles
            17 - Stores EBX renames and original paths by GUID
        */

        private static readonly object OperationGate = new();
        private IProjectStorage m_storage;
        // True while every asset change since m_storage's last load or save is still marked dirty.
        // Clearing dirty flags after writing somewhere else breaks that, so the next save of the
        // active folder project must serialize every graph.
        private bool m_dirtyFlagsMatchStorage;

        public ProjectFormat Format { get; private set; }
        public string DisplayName => Format == ProjectFormat.Folder
            ? (string.IsNullOrEmpty(filename) ? "New Project" : new DirectoryInfo(Path.GetDirectoryName(filename)).Name)
            : (string.IsNullOrEmpty(filename) ? "New Project.fbproject" : Path.GetFileName(filename));

        public string Filename
        {
            get => filename;
            set
            {
                filename = string.IsNullOrEmpty(value) ? "" : NormalizePath(value);
                if (filename.Length > 0)
                    Format = FormatOf(filename);
                m_storage = null;
            }
        }

        public string Profile { get => gameProfile; set => gameProfile = value; }
        public bool RequiresNewProfile { get => requiresNewProfile; set => requiresNewProfile = value; }
        public bool IsDirty => App.AssetManager != null &&
            (App.AssetManager.HasProjectChanges || App.AssetManager.GetDirtyCount() != 0 || modSettings.IsDirty);
        public ModSettings ModSettings => modSettings;

        private string filename = "";
        private DateTime creationDate;
        private DateTime modifiedDate;
        public uint gameVersion;
        private string gameProfile;
        private bool requiresNewProfile;
        private ModSettings modSettings;

        public FrostyProject() : this(ProjectFormat.SingleFile) { }

        public FrostyProject(ProjectFormat format)
        {
            Format = format;
            creationDate = modifiedDate = DateTime.Now;
            modSettings = new ModSettings { Author = Config.Get("ModAuthor", "") };
            modSettings.ClearDirtyFlag();
        }

        public static string NormalizePath(string path)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(path);
            path = Path.GetFullPath(path);
            if (Directory.Exists(path))
                path = Path.Combine(path, "project.yaml");
            return path;
        }

        private static ProjectFormat FormatOf(string path) =>
            Path.GetFileName(path).Equals("project.yaml", StringComparison.OrdinalIgnoreCase)
                ? ProjectFormat.Folder : ProjectFormat.SingleFile;

        private static IProjectStorage Storage(ProjectFormat format, bool conversion = false) =>
            format == ProjectFormat.Folder ? new FolderProjectStorage() :
                new SingleFileProjectStorage(App.FileSystemManager, conversion);

        private static ProjectCatalog Catalog() => new(App.AssetManager, new ProjectPlugins());

        public bool Load(string inFilename)
        {
            string path = NormalizePath(inFilename);
            var format = FormatOf(path);
            var storage = Storage(format);
            string profile = storage.Probe(path);
            bool legacy = profile == null;
            if (legacy)
                profile = LegacyProjectReader.Probe(path);
            bool bootstrap = !ProfilesLibrary.HasLoadedProfile;
            if (bootstrap)
            {
                if (!ProfilesLibrary.HasProfile(profile))
                    throw new InvalidDataException($"Unknown game profile '{profile}'.");
                App.ClearProfileData();
                if (!App.LoadProfile(profile))
                    return false;
                storage = Storage(format);
            }
            else if (!string.Equals(profile, ProfilesLibrary.ProfileName, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException($"Open the {profile} profile to load this project.");

            FrostyTaskWindow.ShowProjectTask("Loading Project", path, _ => LoadState(path, storage, legacy, bootstrap));
            return true;
        }

        // Invoked only after the profile has been initialized. No dependency on WPF.
        internal void LoadState(string path, IProjectStorage storage, bool legacy = false, bool bootstrap = false)
        {
            lock (OperationGate)
            {
                var state = legacy ? ((SingleFileProjectStorage)storage).Read(path, true) : storage.Read(path);
                Catalog().Replace(state, false);
                gameProfile = state.Profile;
                gameVersion = state.GameVersion;
                creationDate = new DateTime(state.CreatedTicks);
                modifiedDate = new DateTime(state.ModifiedTicks);
                modSettings = state.Settings;
                modSettings.ClearDirtyFlag();
                requiresNewProfile = bootstrap;
                filename = path;
                Format = FormatOf(path);
                m_storage = storage;
                m_dirtyFlagsMatchStorage = true;
            }
        }

        public void Merge(string path, bool overwrite)
        {
            lock (OperationGate)
            {
                path = NormalizePath(path);
                if (string.Equals(path, filename, StringComparison.OrdinalIgnoreCase))
                    throw new IOException("Choose a different project to merge.");
                if (m_storage is FolderProjectStorage folder)
                    folder.CheckForExternalChanges(filename);
                var storage = Storage(FormatOf(path));
                string profile = storage.Probe(path);
                bool legacy = profile == null;
                profile ??= LegacyProjectReader.Probe(path);
                if (!string.Equals(profile, ProfilesLibrary.ProfileName, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException($"Cannot import {profile} into {ProfilesLibrary.ProfileName}.");
                var source = legacy ? LegacyProjectReader.Read(path, App.FileSystemManager) : storage.Read(path);
                var catalog = Catalog();
                var previous = catalog.Capture();
                previous.GameVersion = gameVersion != 0 ? gameVersion : App.FileSystemManager.Head;
                var combined = ProjectMergePlanner.Combine(previous, source, overwrite);
                // Verify the target codec before mutating the active session. The null sink
                // validates binary representation without materializing a conversion file.
                if (Format == ProjectFormat.SingleFile && storage is FolderProjectStorage)
                {
                    using var check = new BinaryProjectWriter(Stream.Null, App.FileSystemManager, true);
                    check.WriteProject(combined);
                }
                else if (Format == ProjectFormat.Folder && storage is SingleFileProjectStorage)
                {
                    foreach (var asset in source.Assets.Where(a => a.Graph != null))
                        ProjectEbxYaml.Write(asset.Graph);
                }
                catalog.Replace(combined, true, previous);
            }
        }

        public void SaveAs(string path) => Persist(NormalizePath(path), true, true);

        public void Save(string overrideFilename = "", bool updateDirtyState = true)
        {
            bool snapshot = !string.IsNullOrEmpty(overrideFilename);
            Persist(NormalizePath(snapshot ? overrideFilename : filename), false, updateDirtyState);
        }

        private void Persist(string path, bool saveAs, bool updateDirtyState)
        {
            lock (OperationGate)
            {
                var target = FormatOf(path);
                if (saveAs && target == ProjectFormat.SingleFile && !path.EndsWith(".fbproject", StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("Select a .fbproject file or a folder project.yaml.");
                bool same = StringComparer.OrdinalIgnoreCase.Equals(path, filename);
                bool detached = !same && !saveAs;
                if (!same && filename.Length > 0)
                {
                    if ((Format == ProjectFormat.Folder && IsInside(path, Path.GetDirectoryName(filename))) ||
                        (target == ProjectFormat.Folder && IsInside(filename, Path.GetDirectoryName(path))))
                        throw new IOException("Choose a destination outside the source project.");
                }
                if (saveAs && m_storage is FolderProjectStorage current)
                    current.CheckForExternalChanges(filename);
                var provider = same && m_storage != null ? m_storage : Storage(target, target != Format);
                bool overwriteSnapshot = detached && target == ProjectFormat.Folder && File.Exists(path);
                if (overwriteSnapshot)
                {
                    // The snapshot is replaced wholesale, so hash its files instead of decoding them.
                    if (provider is FolderProjectStorage snapshotFolder)
                        snapshotFolder.ReadBaseline(path);
                    else
                        provider.Read(path);
                }

                var catalog = Catalog();
                var state = catalog.Capture();
                state.CreatedTicks = creationDate.Ticks;
                state.ModifiedTicks = target == ProjectFormat.Folder || (saveAs && filename.Length != 0)
                    ? modifiedDate.Ticks : DateTime.Now.Ticks;
                state.GameVersion = saveAs && filename.Length != 0 ? gameVersion : App.FileSystemManager.Head;
                state.Settings = modSettings;
                ProjectCatalog.Validate(state);
                if (target == ProjectFormat.SingleFile && state.Assets.Any(a => a.RemovedBundles.Count != 0))
                    throw new InvalidDataException("Bundle removals cannot be stored in .fbproject. Save as a folder or revert those removals.");

                bool saveAsTarget = !same && !overwriteSnapshot;
                // Dirty flags describe changes since the active project's last load or save. Snapshots
                // never clear them, so only the active folder storage can trust them.
                if (provider is FolderProjectStorage folderStorage && same && ReferenceEquals(provider, m_storage) &&
                    m_dirtyFlagsMatchStorage)
                    folderStorage.Write(path, state, saveAsTarget, true);
                else
                    provider.Write(path, state, saveAsTarget);
                if (!detached)
                {
                    filename = path;
                    Format = target;
                    m_storage = provider;
                    m_dirtyFlagsMatchStorage = true;
                    gameProfile = state.Profile;
                    gameVersion = state.GameVersion;
                    modifiedDate = new DateTime(state.ModifiedTicks);
                }
                if (updateDirtyState)
                {
                    if (detached)
                        m_dirtyFlagsMatchStorage = false;
                    catalog.AcceptChanges();
                    modSettings.ClearDirtyFlag();
                }
            }
        }

        private static bool IsInside(string path, string root) =>
            path.StartsWith(Path.TrimEndingDirectorySeparator(root) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);

        public ModSettings GetModSettings() => modSettings;

        public void WriteToMod(string filename, ModSettings overrideSettings)
        {
            lock (OperationGate)
            {
                if (m_storage is FolderProjectStorage folder)
                    folder.CheckForExternalChanges(this.filename);
                Catalog().ValidateModExport();
                string destination = Path.GetFullPath(filename);
                if (string.Equals(destination, this.filename, StringComparison.OrdinalIgnoreCase))
                    throw new IOException("Choose a mod destination distinct from the project.");
                string temporary = Path.Combine(Path.GetDirectoryName(destination), $".{Guid.NewGuid():N}.tmp");
                var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write);
                try
                {
                    using (stream)
                    using (var writer = new FrostyModWriter(stream, overrideSettings))
                        writer.WriteProject(this);
                    File.Move(temporary, destination, true);
                }
                finally
                {
                    File.Delete(temporary);
                }
            }
        }

        public static void SaveLinkedAssets(AssetEntry entry, NativeWriter writer)
        {
            writer.Write(entry.LinkedAssets.Count);
            foreach (AssetEntry linkedEntry in entry.LinkedAssets)
            {
                writer.WriteNullTerminatedString(linkedEntry.AssetType);
                if (linkedEntry is ChunkAssetEntry assetEntry)
                    writer.Write(assetEntry.Id);
                else
                    writer.WriteNullTerminatedString(linkedEntry.Name);
            }
        }

        public static List<AssetEntry> LoadLinkedAssets(NativeReader reader)
        {
            int numItems = reader.ReadInt();
            List<AssetEntry> linkedEntries = new List<AssetEntry>();

            for (int i = 0; i < numItems; i++)
            {
                string type = reader.ReadNullTerminatedString();
                if (type == "ebx")
                {
                    string name = reader.ReadNullTerminatedString();
                    EbxAssetEntry ebxEntry = App.AssetManager.GetEbxEntry(name);
                    if (ebxEntry != null)
                        linkedEntries.Add(ebxEntry);
                }
                else if (type == "res")
                {
                    string name = reader.ReadNullTerminatedString();
                    ResAssetEntry resEntry = App.AssetManager.GetResEntry(name);
                    if (resEntry != null)
                        linkedEntries.Add(resEntry);
                }
                else if (type == "chunk")
                {
                    Guid id = reader.ReadGuid();
                    ChunkAssetEntry chunkEntry = App.AssetManager.GetChunkEntry(id);
                    if (chunkEntry != null)
                        linkedEntries.Add(chunkEntry);
                }
                else
                {
                    string name = reader.ReadNullTerminatedString();
                    AssetEntry customEntry = App.AssetManager.GetCustomAssetEntry(type, name);
                    if (customEntry != null)
                        linkedEntries.Add(customEntry);
                }
            }

            if (linkedEntries.Count != numItems)
                throw new InvalidDataException("One or more linked assets are missing from the active profile.");
            return linkedEntries;
        }

        public static void LoadLinkedAssets(DbObject asset, AssetEntry entry, uint version)
        {
            if (version == 2)
            {
                // old projects can only store one linked asset
                string linkedAssetType = asset.GetValue<string>("linkedAssetType");
                if (linkedAssetType == "res")
                {
                    string name = asset.GetValue<string>("linkedAssetId");
                    entry.LinkedAssets.Add(App.AssetManager.GetResEntry(name));
                }
                else if (linkedAssetType == "chunk")
                {
                    Guid id = asset.GetValue<Guid>("linkedAssetId");
                    entry.LinkedAssets.Add(App.AssetManager.GetChunkEntry(id));
                }
            }
            else
            {
                foreach (DbObject linkedAsset in asset.GetValue<DbObject>("linkedAssets"))
                {
                    string type = linkedAsset.GetValue<string>("type");
                    if (type == "ebx")
                    {
                        string name = linkedAsset.GetValue<string>("id");
                        EbxAssetEntry ebxEntry = App.AssetManager.GetEbxEntry(name);
                        if (ebxEntry != null)
                            entry.LinkedAssets.Add(ebxEntry);
                    }
                    else if (type == "res")
                    {
                        string name = linkedAsset.GetValue<string>("id");
                        ResAssetEntry resEntry = App.AssetManager.GetResEntry(name);
                        if (resEntry != null)
                            entry.LinkedAssets.Add(resEntry);
                    }
                    else if (type == "chunk")
                    {
                        Guid id = linkedAsset.GetValue<Guid>("id");
                        ChunkAssetEntry chunkEntry = App.AssetManager.GetChunkEntry(id);
                        if (chunkEntry != null)
                            entry.LinkedAssets.Add(chunkEntry);
                    }
                    else
                    {
                        string name = linkedAsset.GetValue<string>("id");
                        AssetEntry customEntry = App.AssetManager.GetCustomAssetEntry(type, name);
                        if (customEntry != null)
                            entry.LinkedAssets.Add(customEntry);
                    }
                }
            }
        }

    }
}
