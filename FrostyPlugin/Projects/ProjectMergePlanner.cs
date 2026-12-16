using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Frosty.Core.Projects
{
    internal static class ProjectMergePlanner
    {
        // Both arguments are detached snapshots. Destination metadata and project kind stay with the session.
        public static ProjectState Combine(ProjectState destination, ProjectState source, bool overwrite)
        {
            ProjectCatalog.Validate(destination);
            ProjectCatalog.Validate(source);
            if (!StringComparer.OrdinalIgnoreCase.Equals(destination.Profile, source.Profile) ||
                (destination.GameVersion != 0 && source.GameVersion != 0 && destination.GameVersion != source.GameVersion))
                throw new InvalidDataException("Projects must use the same game profile and version. Update a working copy first.");

            var result = new ProjectState
            {
                Profile = destination.Profile, GameVersion = destination.GameVersion, Settings = destination.Settings,
                CreatedTicks = destination.CreatedTicks, ModifiedTicks = destination.ModifiedTicks,
                SuperBundles = destination.SuperBundles.Union(source.SuperBundles, StringComparer.OrdinalIgnoreCase).ToList(),
                Sections = ProjectSections.Merge(destination.Sections, source.Sections, overwrite)
            };
            var bundles = new Dictionary<string, ProjectBundle>(StringComparer.OrdinalIgnoreCase);
            foreach (var bundle in destination.Bundles.Concat(source.Bundles))
            {
                if (!bundles.TryAdd(bundle.Name, bundle) && bundles[bundle.Name] != bundle)
                    throw new InvalidDataException($"Bundle '{bundle.Name}' has conflicting definitions.");
            }
            result.Bundles.AddRange(bundles.Values);

            var assets = new Dictionary<string, ProjectAsset>(StringComparer.OrdinalIgnoreCase);
            foreach (var asset in destination.Assets)
                assets.Add(Key(asset), asset.CopyForMerge());
            foreach (var incoming in source.Assets)
            {
                incoming.Dirty = true;
                if (assets.TryAdd(Key(incoming), incoming))
                    continue;

                var local = assets[Key(incoming)];
                if (local.Added != incoming.Added ||
                    (local.Id != Guid.Empty && incoming.Id != Guid.Empty && local.Id != incoming.Id) ||
                    (local.Rid != 0 && incoming.Rid != 0 && local.Rid != incoming.Rid) ||
                    (local.ResType != 0 && incoming.ResType != 0 && local.ResType != incoming.ResType) ||
                    !StringComparer.OrdinalIgnoreCase.Equals(local.Name, incoming.Name))
                    throw new InvalidDataException($"Conflicting identity or rename for {incoming.Kind} '{incoming.Name}'.");
                var chosen = incoming.HasData && (overwrite || !local.HasData) ? incoming : local;
                var other = chosen == local ? incoming : local;
                // Conflicting payloads retain their matching dependency chain. Membership-only
                // changes are independent and must not erase existing data.
                if (!local.HasData || !incoming.HasData)
                    chosen.Links = chosen.Links.Union(other.Links).ToList();
                chosen.Bundles = local.Bundles.Union(incoming.Bundles).ToList();
                chosen.RemovedBundles = local.RemovedBundles.Union(incoming.RemovedBundles).ToList();
                chosen.SuperBundles = local.SuperBundles.Union(incoming.SuperBundles).ToList();
                chosen.Dirty = true;
                assets[Key(incoming)] = chosen;
            }
            result.Assets.AddRange(assets.Values);
            ProjectCatalog.Validate(result);
            return result;
        }

        private static string Key(ProjectAsset asset) => asset.Kind + "/" + (asset.OriginalName ?? asset.Name);
    }
}
