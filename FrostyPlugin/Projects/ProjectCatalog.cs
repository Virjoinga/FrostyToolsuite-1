using Frosty.Hash;
using FrostySdk;
using FrostySdk.IO;
using FrostySdk.Managers;
using FrostySdk.Managers.Entries;
using FrostySdk.Resources;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Frosty.Core.Projects
{
    // Shared boundary between both storage providers and the live SDK catalog.
    internal sealed class ProjectCatalog
    {
        private readonly AssetManager m_manager;
        private readonly IProjectPlugins m_plugins;

        public ProjectCatalog(AssetManager manager, IProjectPlugins plugins)
        {
            m_manager = manager;
            m_plugins = plugins;
        }

        private IEnumerable<AssetEntry> Entries() => m_manager.EnumerateEbx().Cast<AssetEntry>()
            .Concat(m_manager.EnumerateRes()).Concat(m_manager.EnumerateChunks());

        private IEnumerable<AssetEntry> Changes() => Entries()
            .Where(entry => entry.IsAdded || entry.IsModified || entry.LinkedAssets.Count != 0);

        public void ValidateModExport()
        {
            if (m_manager.EnumerateSuperBundles(true).Any())
                throw new InvalidDataException("New superbundle definitions cannot be exported in the current .fbmod format.");
            var removed = Entries().FirstOrDefault(entry => entry.RemBundles.Count > 0);
            if (removed != null)
                throw new InvalidDataException($"The current .fbmod format cannot remove bundle membership for '{removed.Name}'.");
        }

        public void AcceptChanges()
        {
            foreach (var entry in Entries())
                if (entry.IsDirty)
                    entry.IsDirty = false;
            foreach (var entry in m_plugins.ModifiedEntries())
                entry.IsDirty = false;
            m_manager.HasProjectChanges = false;
        }

        public ProjectState Capture()
        {
            var state = new ProjectState { Profile = ProfilesLibrary.ProfileName };
            state.SuperBundles.AddRange(m_manager.EnumerateSuperBundles(true).Select(s => s.Name));
            foreach (var b in m_manager.EnumerateBundles(modifiedOnly: true))
                state.Bundles.Add(new ProjectBundle(b.Name, SuperName(b.SuperBundleId), b.Type));

            foreach (var entry in Changes())
            {
                var asset = new ProjectAsset
                {
                    Name = entry.Name, Kind = entry.AssetType, Dirty = entry.IsDirty, Added = entry.IsAdded,
                    Bundles = entry.AddedBundles.Select(BundleName).ToList(),
                    RemovedBundles = entry.RemBundles.Select(BundleName).ToList(),
                    Links = entry.LinkedAssets.Select(e => new ProjectLink(e.AssetType, e.Name)).ToList()
                };
                var data = entry.HasModifiedData ? entry.ModifiedEntry : null;
                switch (entry)
                {
                    case EbxAssetEntry ebx:
                        asset.Id = ebx.Guid;
                        asset.OriginalName = ebx.OriginalName;
                        asset.Transient = data?.IsTransientModified ?? false;
                        break;
                    case ResAssetEntry res:
                        asset.Rid = res.ResRid;
                        asset.ResType = res.ResType;
                        asset.AddedMeta = res.IsAdded ? res.ResMeta : null;
                        asset.ResMeta = data?.ResMeta;
                        break;
                    case ChunkAssetEntry chunk:
                        asset.Id = chunk.Id;
                        asset.AddedH32 = chunk.H32;
                        asset.FirstMip = data?.FirstMip ?? chunk.FirstMip;
                        asset.H32 = data?.H32 ?? chunk.H32;
                        asset.SuperBundles = chunk.AddedSuperBundles.Select(SuperName).ToList();
                        if (data != null)
                        {
                            asset.LogicalOffset = data.LogicalOffset;
                            asset.LogicalSize = data.LogicalSize;
                            asset.RangeStart = data.RangeStart;
                            asset.RangeEnd = data.RangeEnd;
                            asset.AddToChunkBundle = data.AddToChunkBundle;
                        }
                        break;
                }
                if (data != null)
                {
                    asset.UserData = data.UserData ?? "";
                    asset.Hash = data.Sha1;
                    asset.OriginalSize = data.OriginalSize;
                    if (data.DataObject is EbxAsset graph)
                        asset.Graph = graph;
                    else if (data.DataObject is ModifiedResource delta)
                    {
                        asset.Custom = true;
                        asset.Data = delta.Save();
                        asset.CustomDependencies.AddRange(data.DependentAssets);
                    }
                    else if (data.DataObject == null)
                        asset.Data = data.Data;
                    else
                        throw new InvalidDataException($"Unsupported modification for {entry.Name}: {data.DataObject.GetType()}");
                }
                state.Assets.Add(asset);
            }
            state.Sections = m_plugins.Capture(state.Assets.Any(a => a.OriginalName != null) ? 17u : 16u);
            return state;
        }

        private string BundleName(int id) => id >= 0 && m_manager.GetBundleEntry(id) is BundleEntry b
            ? b.Name : throw new InvalidDataException($"Unresolved bundle index {id}.");
        private string SuperName(int id) => id >= 0 && m_manager.GetSuperBundle(id) is SuperBundleEntry b
            ? b.Name : throw new InvalidDataException($"Unresolved superbundle index {id}.");

        // Restore the previous graph and dirty flags if a plugin or catalog operation fails.
        public void Replace(ProjectState state, bool merge, ProjectState previous = null)
        {
            Validate(state);
            previous ??= Capture();
            // Preserve the entry instances held by already-open tabs on failed imports.
            var originals = previous.Assets.Where(a => a.Added).ToDictionary(a => a, a => Resolve(a.Kind, a.Name));
            bool structuralDirty = m_manager.HasProjectChanges;
            var dirtyCustom = m_plugins.ModifiedEntries().Where(x => x.IsDirty).ToList();
            try
            {
                Apply(state, merge);
            }
            catch (Exception failure)
            {
                try
                {
                    Apply(previous, false, originals);
                    foreach (var entry in dirtyCustom)
                        entry.IsDirty = true;
                    m_manager.HasProjectChanges = structuralDirty;
                }
                catch (Exception rollback)
                {
                    throw new AggregateException("Project load and rollback failed. Do not save over the original.", failure, rollback);
                }
                throw;
            }
        }

        internal static void Validate(ProjectState state)
        {
            if (!string.Equals(state.Profile, ProfilesLibrary.ProfileName, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException($"Project requires profile {state.Profile}, active profile is {ProfilesLibrary.ProfileName}.");
            if (state.SuperBundles.Any(string.IsNullOrWhiteSpace) ||
                state.SuperBundles.Distinct(StringComparer.OrdinalIgnoreCase).Count() != state.SuperBundles.Count ||
                state.Bundles.Any(b => string.IsNullOrWhiteSpace(b.Name) || string.IsNullOrWhiteSpace(b.SuperBundle)) ||
                state.Bundles.Select(b => b.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count() != state.Bundles.Count)
                throw new InvalidDataException("Duplicate or empty bundle or superbundle definition.");
            var byKey = new Dictionary<string, ProjectAsset>(StringComparer.OrdinalIgnoreCase);
            var ids = new HashSet<(string, Guid)>();
            var rids = new HashSet<ulong>();
            foreach (var a in state.Assets)
            {
                if (a.Kind is not ("ebx" or "res" or "chunk") || string.IsNullOrWhiteSpace(a.Name) ||
                    !byKey.TryAdd(a.Kind + "/" + a.Name, a))
                    throw new InvalidDataException($"Duplicate or invalid {a.Kind} asset '{a.Name}'.");
                if (a.OriginalName != null && (a.Kind != "ebx" || a.Id == Guid.Empty ||
                    (!string.Equals(a.Name, a.OriginalName, StringComparison.OrdinalIgnoreCase) &&
                     !byKey.TryAdd("ebx/" + a.OriginalName, a))))
                    throw new InvalidDataException($"Invalid or overlapping rename: {a.OriginalName} → {a.Name}.");
                if (a.Id != Guid.Empty && !ids.Add((a.Kind, a.Id)))
                    throw new InvalidDataException($"Duplicate {a.Kind} GUID {a.Id} on {a.Name}.");
                if (a.Kind == "res" && a.Rid != 0 && !rids.Add(a.Rid))
                    throw new InvalidDataException($"Duplicate RES identifier {a.Rid} on {a.Name}.");
                if (a.Kind == "chunk" && (a.Id == Guid.Empty || !Guid.TryParse(a.Name, out Guid id) || id != a.Id))
                    throw new InvalidDataException($"Invalid chunk identity {a.Name}.");
                if ((a.Graph != null && (a.Data != null || a.Kind != "ebx" || !a.Graph.IsValid || a.Graph.FileGuid != a.Id)) ||
                    (a.Custom && (a.Kind == "chunk" || a.Data == null)) ||
                    (a.Kind == "ebx" && a.Data != null && !a.Custom) ||
                    (a.Added && a.Kind == "ebx" && (a.Id == Guid.Empty || a.Graph == null)) ||
                    (a.Added && a.Kind == "res" && a.AddedMeta?.Length != 16))
                    throw new InvalidDataException($"Invalid {a.Kind} payload or identity for {a.Name}.");
                if (!a.HasData && (a.UserData.Length != 0 || a.Hash != Sha1.Zero || a.ResMeta != null || a.Transient ||
                    a.OriginalSize != 0 || a.LogicalSize != 0 || a.LogicalOffset != 0 || a.RangeStart != 0 ||
                    a.RangeEnd != 0 || !a.AddToChunkBundle))
                    throw new InvalidDataException($"Metadata for {a.Name} requires a modified payload.");
                if (a.Bundles.Intersect(a.RemovedBundles).Any())
                    throw new InvalidDataException($"Incompatible bundle changes on {a.Name}.");
            }

            // LinkedAssets drives recursive IsDirty/IsModified getters. EBX pointers are a separate graph.
            var visited = new HashSet<ProjectAsset>();
            var path = new HashSet<ProjectAsset>();
            void Visit(ProjectAsset asset)
            {
                if (visited.Contains(asset))
                    return;
                if (path.Count >= 256 || !path.Add(asset))
                    throw new InvalidDataException($"Cyclic or excessively deep linked assets at {asset.Name}.");
                foreach (var link in asset.Links)
                    if (byKey.TryGetValue(link.Type + "/" + link.Name, out var target))
                        Visit(target);
                path.Remove(asset);
                visited.Add(asset);
            }
            foreach (var asset in state.Assets)
                Visit(asset);
        }

        private void Apply(ProjectState state, bool merge, Dictionary<ProjectAsset, AssetEntry> originals = null)
        {
            bool restoring = originals != null;
            m_manager.Reset();
            foreach (string name in state.SuperBundles)
                if (!m_manager.AddSuperBundle(name).Added)
                    throw new InvalidDataException($"Superbundle '{name}' already exists in the game.");
            var supers = m_manager.EnumerateSuperBundles().Select((b, i) => (b.Name, i))
                .GroupBy(b => b.Name, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First().i, StringComparer.OrdinalIgnoreCase);
            int SuperId(string name) => supers.TryGetValue(name, out int id) ? id
                : throw new InvalidDataException($"Missing superbundle '{name}' for {state.Profile}.");
            foreach (var b in state.Bundles)
            {
                int sb = SuperId(b.SuperBundle);
                var existing = m_manager.AddBundle(b.Name, b.Type, sb);
                if (!existing.Added || existing.Type != b.Type || existing.SuperBundleId != sb)
                    throw new InvalidDataException($"Conflicting bundle definition {b.Name}.");
            }
            var bundles = m_manager.EnumerateBundles().Select((b, i) => (b.Name, i))
                .GroupBy(b => b.Name).ToDictionary(g => g.Key, g => g.First().i);
            int BundleId(string name) => bundles.TryGetValue(name, out int id) ? id
                : throw new InvalidDataException($"Missing bundle '{name}' for {state.Profile}.");

            var owners = new Dictionary<int, AssetEntry>();
            foreach (var a in state.Assets.Where(a => a.Kind != "chunk"))
            {
                if (a.Added)
                {
                    if (a.Kind == "ebx")
                    {
                        if (m_manager.GetEbxEntry(a.Id) != null || m_manager.GetEbxEntry(a.Name) != null)
                            throw new InvalidDataException($"EBX already exists: {a.Name} ({a.Id}).");
                        m_manager.AddEbx(restoring ? (EbxAssetEntry)originals[a] : new EbxAssetEntry { Name = a.Name, Guid = a.Id, Type = a.Graph.RootObject.GetType().Name });
                    }
                    else
                    {
                        if (m_manager.GetResEntry(a.Rid) != null || m_manager.GetResEntry(a.Name) != null)
                            throw new InvalidDataException($"RES already exists: {a.Name} ({a.Rid}).");
                        m_manager.AddRes(restoring ? (ResAssetEntry)originals[a] : new ResAssetEntry { Name = a.Name, ResType = a.ResType, ResRid = a.Rid, ResMeta = a.AddedMeta });
                    }
                }
                if (a.OriginalName != null)
                {
                    var original = m_manager.GetEbxEntry(a.Id);
                    if (original == null || (!original.IsAdded && !string.Equals(original.Name, a.OriginalName, StringComparison.OrdinalIgnoreCase))
                        || !m_manager.RestoreEbxRename(original, a.OriginalName, a.Name))
                        throw new InvalidDataException($"Cannot restore rename {a.OriginalName} → {a.Name} ({a.Id}).");
                }
                var entry = Resolve(a.Kind, a.Name);
                if ((entry is EbxAssetEntry e && a.Id != Guid.Empty && e.Guid != a.Id) ||
                    (entry is ResAssetEntry r && ((a.Rid != 0 && r.ResRid != a.Rid) || (a.ResType != 0 && r.ResType != a.ResType))))
                    throw new InvalidDataException($"Catalog identity mismatch for {a.Name}.");
                owners.TryAdd(Fnv1.HashString(a.Name), entry);
            }

            foreach (var a in state.Assets.Where(a => a.Kind == "chunk"))
            {
                var chunk = m_manager.GetChunkEntry(a.Id);
                if (chunk == null && (a.Added || a.HasData))
                {
                    chunk = restoring ? (ChunkAssetEntry)originals[a] : new ChunkAssetEntry { Id = a.Id, H32 = a.Added ? a.AddedH32 : a.H32 };
                    m_manager.AddChunk(chunk);
                    if (!a.Added && owners.TryGetValue(a.H32, out var owner))
                        chunk.AddToBundles(owner.Bundles);
                }
                else if (a.Added)
                    throw new InvalidDataException($"Chunk already exists: {a.Id}.");
            }

            var installed = new List<(AssetEntry Entry, bool Dirty, bool HasData)>(state.Assets.Count);
            foreach (var a in state.Assets)
            {
                var entry = Resolve(a.Kind, a.Name);
                entry.AddedBundles.AddRange(a.Bundles.Select(BundleId));
                entry.RemBundles.AddRange(a.RemovedBundles.Select(BundleId));
                if (entry is ChunkAssetEntry chunk)
                {
                    chunk.AddedSuperBundles.AddRange(a.SuperBundles.Select(SuperId));
                    if (!a.HasData)
                        chunk.SetProjectMetadata(a.H32, a.FirstMip);
                }
                if (a.HasData)
                {
                    var data = new ModifiedAssetEntry
                    {
                        UserData = a.UserData, IsTransientModified = a.Transient, Sha1 = a.Hash,
                        OriginalSize = a.OriginalSize, ResMeta = a.ResMeta, LogicalOffset = a.LogicalOffset,
                        LogicalSize = a.LogicalSize, RangeStart = a.RangeStart, RangeEnd = a.RangeEnd,
                        H32 = a.H32, FirstMip = a.FirstMip, AddToChunkBundle = a.AddToChunkBundle
                    };
                    if (a.Custom)
                    {
                        data.DataObject = m_plugins.ReadDelta(entry, a.Data);
                        data.DependentAssets.AddRange(a.CustomDependencies);
                    }
                    else if (a.Graph != null)
                    {
                        data.DataObject = a.Graph;
                        data.DependentAssets.AddRange(a.Graph.Dependencies);
                    }
                    else
                        data.Data = a.Data;
                    entry.ModifiedEntry = data;
                }
                entry.LinkedAssets.AddRange(a.Links.Select(l => Resolve(l.Type, l.Name)));
                installed.Add((entry, (merge || restoring) && a.Dirty, a.HasData));
            }

            m_plugins.Apply(state.Sections);
            foreach (var entry in m_plugins.ModifiedEntries())
                entry.IsDirty = merge;
            m_manager.HasProjectChanges = merge;

            // Subscribers such as the localization editor refresh their cached data on
            // AssetModified. Notify only after all links and plugin sections are in place.
            foreach (var (entry, dirty, hasData) in installed)
            {
                entry.IsDirty = dirty;
                if (hasData && !dirty)
                    entry.OnModified();
            }
        }

        private AssetEntry Resolve(string type, string name)
        {
            AssetEntry result = type switch
            {
                "ebx" => m_manager.GetEbxEntry(name),
                "res" => m_manager.GetResEntry(name),
                "chunk" => m_manager.GetChunkEntry(Guid.Parse(name)),
                _ => m_manager.GetCustomAssetEntry(type, name)
            };
            return result ?? throw new InvalidDataException($"Missing {type} asset '{name}' in the active game or project.");
        }
    }

    internal interface IProjectPlugins
    {
        IEnumerable<AssetEntry> ModifiedEntries();
        List<ProjectSection> Capture(uint version);
        void Apply(List<ProjectSection> sections);
        ModifiedResource ReadDelta(AssetEntry entry, byte[] bytes);
    }
}
