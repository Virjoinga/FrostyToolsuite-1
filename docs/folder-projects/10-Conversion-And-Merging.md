# Conversion And Merging

[Research index](00-Research-Summary.md) · 1.0.7 @ eae6b79b73

## Why the existing merger must share decoding

`ProjectMergerMenuExtension.MenuItemClicked` opens its own .fbproject FileStream in a task, offers to continue on magic mismatch, rejects <9 without DB migration, skips profile/settings/images and immediately adds entries to the live manager. `ProjectUpdaterMenuExtension` has the same body under a different menu label. It targets net48 and is outside the main solution. Treat its deployment separately. [Plugins/FrostyProjectMerger/ProjectMerger.cs L17–145](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/Plugins/FrostyProjectMerger/ProjectMerger.cs#L17-L145) [Plugins/ProjectUpdaterPlugin/ProjectUpdater.cs L17–145](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/Plugins/ProjectUpdaterPlugin/ProjectUpdater.cs#L17-L145) [Plugins/ProjectUpdaterPlugin/ProjectUpdaterPlugin.csproj L1–10](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/Plugins/ProjectUpdaterPlugin/ProjectUpdaterPlugin.csproj#L1-L10)

| Divergence | Consequence inferred from source |
|---|---|
| No maximum version/profile guard or v17 rename table between added CHUNK and modified EBX [Plugins/FrostyProjectMerger/ProjectMerger.cs L134–162](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/Plugins/FrostyProjectMerger/ProjectMerger.cs#L134-L162) | Wrong-profile edits or misinterpreted counts. Continuing after wrong magic is not DB support. |
| EBX decision reads entry before null check. Overwrite question gated on clean modified entry. Dirty entries can pass even after declining [Plugins/FrostyProjectMerger/ProjectMerger.cs L209–235](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/Plugins/FrostyProjectMerger/ProjectMerger.cs#L209-L235) [Plugins/FrostyProjectMerger/ProjectMerger.cs L334–345](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/Plugins/FrostyProjectMerger/ProjectMerger.cs#L334-L345) | Null dereference or overwriting unsaved work. Dirty is not conflict resolution. |
| No added superbundle list and reads firstMip/H32 at >13 instead of >15 [Plugins/FrostyProjectMerger/ProjectMerger.cs L380–449](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/Plugins/FrostyProjectMerger/ProjectMerger.cs#L380-L449) vs [FrostyPlugin/FrostyProject.cs L935–1012](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostyPlugin/FrostyProject.cs#L935-L1012) | Misalignment for modern records, even an empty superbundle list has a count. |
| Null chunk condition accesses entry when overwrite false, existing chunk path writes with different guard. Catch warns after mutation. No custom tail pass [Plugins/FrostyProjectMerger/ProjectMerger.cs L451–518](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/Plugins/FrostyProjectMerger/ProjectMerger.cs#L451-L518) | Partial imports and missing plugin changes. No rollback. |

## Conversion contract

```mermaid
flowchart LR
  B[Binary source] --> S[Capture current validated changes]
  F[Folder source] --> S
  S --> C{Representable?}
  C -->|no| Report[Keep source and report fields]
  C -->|yes| Stage[Stage chosen provider output]
  Stage --> Verify[Read back and compare]
  Verify --> B2[New binary]
  Verify --> F2[New folder]
```

Use current session including unsaved changes. Opening a file for conversion uses the same detached Read, never a temporary project of the other kind. Hold source read-only and fingerprint before/after. Reject same path, aliases through links and nested targets. Verify staged output with an independent read context. On failure retain location, dirty revisions, source, previous target and actionable diagnostics. On success switch only Save As session and recents. Standalone conversion can leave active session untouched.

| From → to | Target rule |
|---|---|
| Binary → binary | New complete existing v16/17 write, preserving migration semantics. Archive original bytes untouched when historical. |
| Binary → folder | Decode DB/binary once. Resolve renamed identities before links. Write graph YAML, stored bytes, metadata and custom envelopes. |
| Folder → binary | Validate schema, availability and binary representability. Use same writer as binary Save, read back with unchanged baseline. |
| Folder → folder | Full new managed tree, including unchanged assets. Exclude caches, recovery state and .git. Preserve semantics, unrelated source files untouched. |

### Field-by-field preservation gate

Follow chapter 3 as the mapping checklist. Require exact file/profile identity, creation ticks, source game version, five mod strings, image bytes/slots, addition status and typed keys, original/current names, all membership names and links, userData, transient flag, EBX graph comparison, payload bytes/hash/metadata and handler versions. Capture rename-only and linked-only records. Keep original creation date separate from modification time. Ordinary Save stamps current Head/time. A pure conversion must preserve source Head/ticks where supported via explicit writer context without layout changes, or reject incompatible Head instead of silently rebasing. Compare all derived dependencies against the same catalog.

| Gap | Required response before declaring lossless |
|---|---|
| `ModSettings.Link` exported but absent in Save, `SelectedCategory` missing [FrostyPlugin/Mod/ModSettings.cs L31–53](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostyPlugin/Mod/ModSettings.cs#L31-L53) [FrostyPlugin/Mod/ModSettings.cs L79–90](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostyPlugin/Mod/ModSettings.cs#L79-L90) [FrostyPlugin/IO/FrostyModWriter.cs L310–320](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostyPlugin/IO/FrostyModWriter.cs#L310-L320) | Reconstruct selection only when unambiguous, check category text. Block nondefault unrepresentable metadata for conversion. Do not hide in Description. |
| DB-added superbundles, RemBundles, removals or extra fields without binary slots [FrostyPlugin/FrostyProject.cs L174–191](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostyPlugin/FrostyProject.cs#L174-L191) [FrostySdk/Managers/Entries/AssetEntry.cs L58–63](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostySdk/Managers/Entries/AssetEntry.cs#L58-L63) | Revert means absence of a change. No fabricated deletion. Reject meaningful unsupported deltas. |
| CHUNK superbundle-only changes can be dirty yet absent from direct-modified enumeration [FrostySdk/Managers/Entries/ChunkAssetEntry.cs L28–44](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostySdk/Managers/Entries/ChunkAssetEntry.cs#L28-L44) [FrostySdk/Managers/Entries/AssetEntry.cs L80](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostySdk/Managers/Entries/AssetEntry.cs#L80) [FrostySdk/Managers/AssetManager.cs L1328–1336](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostySdk/Managers/AssetManager.cs#L1328-L1336) | Compare captured intent to actual writer eligibility. Require parity fixture or separate baseline correction. |
| Unknown types, original missing catalog entries, failed rename, dropped links, inaccessible tail, unreadable text | Detect during record scan before baseline loader discards evidence. Preserve original for recovery. Require correct profile/SDK/plugin or stop with exact key and section offset. |
| Renumbered internals, transient/boxed restrictions, fixed strings and enum widths | Compare identity graph, values and roots. Reject semantic loss, allow only proven equivalent index remapping. |
| New folder-only settings or plugin data | Keep optional features constrained to binary-representable project semantics. Never require sidecars for a binary project. A new wire field requires separate explicit authorization. |

## Shared merge

```mermaid
flowchart TD
  Input[Either source provider] --> Read[Detached read]
  Session[Either destination session] --> Snapshot[Capture revisions]
  Snapshot --> Plan[Merge planner]
  Read --> Plan
  Plan --> Resolve[Preview choices and validate closure]
  Resolve -->|cancel| Keep[Leave destination untouched]
  Resolve -->|accept| Apply[Apply once with rollback]
  Apply --> Dirty[Same destination kind and path, dirty]
```

Run the same planner for B→B, B→F, F→B and F→F. Destination metadata/settings win by default to match existing import scope. Display incoming metadata and allow explicit per-field selection. Preserve destination creation identity. Never call Reset to inspect source.

1. Check identical profile, game Head, descriptor compatibility, target capabilities and plugin registry. On mismatch block unless an explicit validated update operation resolves it. Pin destination revision.
2. Build key tables by EBX GUID plus original/current names, RES RID plus name/type, CHUNK GUID, bundle parent/name/type and custom manager/type/key. Compare normalized lookup keys and original spelling. Same identity and identical content is a no-op. Different identity at same path, same ID with incompatible additions, rename/rename, delete/edit or alias collisions require resolution. Never silently generate new IDs.
3. Compare modifications against common game base or a verified shared project ancestor. Without ancestor treat different edits to same field or payload as conflict. Default keep destination with explicit accept incoming/skip/cancel. Three-way merge only proven disjoint fields by stable identity. Treat ordered arrays, opaque bytes and linked texture/mesh changes as units. Union independent membership additions, reject incompatible bundle definitions and add/remove conflicts.
4. Use trusted handler-specific merge only if project semantics are defined. Runtime mod Load is insufficient proof. Resolve duplicate deltas atomically. Validate dependent references including transitive links and membership closure after choices. Reject choice that leaves dangling changes.
5. Recheck revisions. Apply accepted additions then renames, payloads, links, memberships, plugins and notifications under rollback protection. Mark changed records and removed keys dirty. Test cancellation, exception after each phase and import twice. No writes until explicit save or separate autosave.

### Menu registration

The merger assembly registers ProjectMergerMenuExtension [Plugins/FrostyProjectMerger/Properties/AssemblyInfo.cs L25–28](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/Plugins/FrostyProjectMerger/Properties/AssemblyInfo.cs#L25-L28). PluginManager scans and processes assembly definitions [FrostyPlugin/Managers/PluginManager.cs L506–530](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostyPlugin/Managers/PluginManager.cs#L506-L530). MainWindow binds MenuItemClicked to the generated menu entry [FrostyEditor/Windows/MainWindow.xaml.cs L160–214](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostyEditor/Windows/MainWindow.xaml.cs#L160-L214). Keep that integration and delegate to the shared planner. Verify that two installed versions do not accidentally expose two import paths.
