using Frosty.Core.Handlers;
using Frosty.Core.Mod;
using FrostySdk;
using FrostySdk.IO;
using FrostySdk.Managers.Entries;
using FrostySdk.Resources;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Frosty.Core.Projects
{
    internal sealed class ProjectPlugins : IProjectPlugins
    {
        private static IEnumerable<string> Keys => App.PluginManager.CustomAssetHandlers.Prepend("legacy");
        private static ICustomAssetCustomActionHandler Handler(string type) =>
            type == "legacy" ? new LegacyCustomActionHandler() :
            App.PluginManager.GetCustomAssetHandler(type) ??
            throw new InvalidDataException($"Missing project handler '{type}'. Install the corresponding plugin.");

        public IEnumerable<AssetEntry> ModifiedEntries() =>
            Keys.SelectMany(type => App.AssetManager.EnumerateCustomAssets(type, true));

        public List<ProjectSection> Capture(uint version)
        {
            var sections = new List<ProjectSection>();
            foreach (string key in Keys)
            {
                // Some third-party callbacks clear dirty flags as a side effect of saving.
                var dirty = App.AssetManager.EnumerateCustomAssets(key, true).Where(x => x.IsDirty).ToList();
                try
                {
                    using var writer = new NativeWriter(new MemoryStream());
                    if (!Handler(key).SaveToProject(writer))
                        throw new InvalidDataException($"Plugin '{key}' could not save its changes.");
                    byte[] bytes = writer.ToByteArray();
                    if (!bytes.AsSpan().StartsWith(Encoding.UTF8.GetBytes(key + "\0")))
                        throw new InvalidDataException($"Invalid section returned by plugin '{key}'.");
                    sections.Add(new ProjectSection(key, version, bytes));
                }
                finally
                {
                    foreach (var entry in dirty)
                        entry.IsDirty = true;
                }
            }
            return sections;
        }

        public void Apply(List<ProjectSection> sections)
        {
            var seen = new HashSet<string>();
            foreach (var section in sections)
            {
                if (section.Version is < 1 or > 17 || section.Count < 1 || section.Count > section.Bytes.Length)
                    throw new InvalidDataException($"Invalid version or section count for {section.Type}.");
                using var input = new ProjectInput(section.Bytes);
                using var reader = new NativeReader(input);
                for (int i = 0; i < section.Count; i++)
                {
                    string type = reader.ReadNullTerminatedString();
                    if ((i == 0 && type != section.Type) || !seen.Add(type))
                        throw new InvalidDataException($"Incorrect or duplicate project handler '{type}'.");
                    long start = reader.Position;
                    if (type is "legacy" or "fs")
                    {
                        // Check catalog keys before handlers which historically ignored missing entries.
                        foreach (var key in ProjectSections.Index(type, input).Keys)
                            if (App.AssetManager.GetCustomAssetEntry(type, key) == null)
                                throw new InvalidDataException($"Missing {type} file '{key}' in the active game.");
                        reader.Position = start;
                    }
                    Handler(type).LoadFromProject(section.Version, reader, type);
                    if (reader.Position <= start)
                        throw new InvalidDataException($"Plugin '{type}' did not consume its section.");
                }
                if (reader.Position != reader.Length)
                    throw new InvalidDataException($"Unread bytes in project section '{section.Type}'.");
            }
        }

        public ModifiedResource ReadDelta(AssetEntry entry, byte[] bytes)
        {
            // Only a handler already registered for this asset can supply the concrete resource type.
            var handler = entry is ResAssetEntry res
                ? App.PluginManager.GetCustomHandler((ResourceType)res.ResType)
                : App.PluginManager.GetCustomHandler(entry.Type);
            if (handler == null)
                throw new InvalidDataException($"A custom handler for '{entry.Name}' ({entry.Type}) is required.");
            using var input = new ProjectInput(bytes);
            using var reader = new NativeReader(input);
            string stored = reader.ReadNullTerminatedString();
            if (stored == "ModifiedShaderBlockDepot")
                stored = "MeshSetPlugin.Resources.ModifiedShaderBlockDepot, MeshSetPlugin";
            // Match the assembly's simple name so older plugin versions can reopen.
            // Resolve only against the already loaded assembly of the registered handler.
            string[] parts = stored.Split(',', 3, StringSplitOptions.TrimEntries);
            string name = parts[0];
            if (name.IndexOfAny(['[', ']', '*', '&', '\\', '`']) >= 0)
                throw new InvalidDataException($"Invalid modification type for '{entry.Name}'.");
            var assembly = handler.GetType().Assembly;
            if (parts.Length > 1 &&
                !string.Equals(parts[1], assembly.GetName().Name, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException($"Modification '{name}' for '{entry.Name}' belongs to an unsupported assembly '{parts[1]}'.");
            var type = assembly.GetType(name, false);
            if (type == null || type.Assembly != assembly || type.IsAbstract ||
                !type.IsSubclassOf(typeof(ModifiedResource)) || type.ContainsGenericParameters)
                throw new InvalidDataException($"Unsupported modification '{name}' for {entry.Name}.");
            var delta = (ModifiedResource)Activator.CreateInstance(type);
            using var payload = new NativeReader(new ProjectInput(bytes, checked((int)reader.Position)));
            delta.ReadInternal(payload);
            if (payload.Position != payload.Length)
            {
                // Offset-based handlers (notably ShaderBlockDepot) finish inside the
                // payload. Require an exact replay so unread trailing data cannot vanish.
                using var replay = new NativeWriter(new MemoryStream());
                delta.SaveInternal(replay);
                if (!bytes.AsSpan(checked((int)reader.Position)).SequenceEqual(replay.ToByteArray()))
                    throw new InvalidDataException($"Plugin could not reproduce the complete modification for {entry.Name}.");
            }
            return delta;
        }
    }
}
