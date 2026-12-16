# Dual Format Architecture

[Research index](00-Research-Summary.md) · 1.0.7 @ eae6b79b73

## Recommendation

Choose option 4. Preserve `Frosty.Core.FrostyProject` as the public document facade and introduce two independent providers over a shared change model. Global services and eager mutation [FrostyPlugin/FrostyProject.cs L598–635](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostyPlugin/FrostyProject.cs#L598-L635), mutable plugin callbacks [FrostyPlugin/FrostyProject.cs L435–450](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostyPlugin/FrostyProject.cs#L435-L450) and the drift in [Plugins/FrostyProjectMerger/ProjectMerger.cs L380–449](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/Plugins/FrostyProjectMerger/ProjectMerger.cs#L380-L449) rule out treating a second document as an isolated project. The following is design only.

| Criterion | 1 Branch inside facade | 2 Providers over live manager | 3 Fully separate state and codecs | 4 Providers and staged changes |
|---|---|---|---|---|
| Initial complexity | Low | Medium | Very high | High |
| Maintenance | Conditions proliferate | Good IO split | Clean after broad rewrite | Clear ownership |
| Backward compatibility | Existing paths coupled | Can wrap current IO | Manager semantics change | Freeze binary fixtures and facade |
| Plugin compatibility | Global preserved | Same, unsafe staging | Likely API changes | Bridge old APIs |
| Performance | Full scans likely | Incremental possible | Depends on remapping | Capture changes once |
| Memory | Little extra | Little extra | Potential duplicate catalog | Changed records and bounded spools |
| Testability | WPF coupled | Fake IO possible | High | Test records without UI |
| Regression risk | High as branches grow | Medium, partial loads | High during migration | Staged, gated |
| Change footprint | Initially small | Facade and providers | All consumers | Core seams and paths |
| Duplication | Repeated decisions | May duplicate application | Low | One apply/merge |
| Parity | Easy to drift | Needs discipline | Shared model | Shared capability checks |
| Extensibility | Low | Good | Excellent | Good without catalog rewrite |

### Proposed boundaries

```mermaid
flowchart TD
  UI[Editor and menu plugins] --> Facade[FrostyProject]
  Facade --> Session[ProjectSession and operation gate]
  Session --> Factory[ProjectStorageFactory]
  Factory --> Single[SingleFileProjectStorage]
  Factory --> Folder[FolderProjectStorage]
  Single <--> Records[ProjectState change records]
  Folder <--> Records
  Folder --> YAML[ProjectEbxYamlReader and ProjectEbxYamlWriter]
  Records <--> Bridge[ProjectStateAdapter]
  Bridge <--> AM[AssetManager and custom managers]
  Records --> Merge[ProjectMergePlanner]
  Merge --> Bridge
  Facade --> Mod[Existing FrostyModWriter]
  AM --> Mod
```

All names here are proposed. Core owns session and provider orchestration. Keep parser library internal to the folder layer. No SDK reference to Core. No storage dependencies in ModSupport. Share testable record contracts without WPF types. A portable helper assembly can own YAML events and filesystem logic if isolation merits packaging cost. Keep mutable Frosty types on the Core adapter side.

| Proposed contract | Responsibility |
|---|---|
| `ProjectLocation(Kind, CanonicalPath)` | Unsaved location can lack path. Binary targets a file. Folder canonical path is manifest. Derive root, display and recovery keys. |
| `ProjectStorageFactory.Resolve(location)` | Select from explicit user choice for new/save. Inspect existing path and validate header/schema for open. Reject ambiguity. |
| `IProjectStorage.Probe(location) → ProjectHeader` | Bounded metadata and requirements before profile selection or catalog mutation. |
| `Read(location, context, cancellation) → ProjectState` | Detached immutable change records, diagnostics, preconditions, stream leases. No session replacement. |
| `CanWrite(state, context) → diagnostics` | Representability, limits, plugins, missing references. Run before destination changes. |
| `Stage(state, target, options) → SaveTransaction` | Full snapshot for new target, incremental plan only against matching folder baseline. Verify staged output. Commit/abort and dispose leases. |
| `ProjectStateAdapter.Capture / Validate / Apply` | Only bridge to manager and trusted adapters. Profile-scoped single writer. Reuse for open, reload, merge and conversion. |
| `ProjectSession` | Current location, settings, baseline fingerprints, dirty revisions, cancellation, recovery state. `ProjectMergePlanner` consumes immutable snapshots, returns conflicts and change plan. |

**ProjectState** is a snapshot or staged change set, never a second game database. Include profile, source Head, effective Head, timestamps, settings and ordered image slots, added bundles with parent/type, identities and rename pairs, typed links, bundle and superbundle deltas, all fields in chapter 3, graph or custom delta or stored bytes or membership-only discriminator, custom sections and diagnostics. Keep source offsets and plugin versions for validation. Retain exact bytes for opaque supported data. Derived indexes and object-to-ID maps are session-local. Reuse immutable buffers or read-only spool leases with lifetime through validation and commit. Never expose mutable references to parallel workers.

```mermaid
flowchart LR
  File[fbproject] --> Probe[Magic and version]
  Probe --> Native[Binary decoder]
  Probe --> DB[DbReader migration]
  Native --> State[Validated records]
  DB --> State
  State --> Writer[Existing v16 or v17 layout]
  Writer --> Stage[Verified sibling file] --> Replace[Replace and retain backup]
```

```mermaid
flowchart LR
  Manifest[project.yaml] --> Discover[Discover typed files]
  Discover --> Validate[Validate keys and pairs]
  Validate --> State[Validated records]
  State --> Diff[Compare dirty revisions and hashes]
  Diff --> Stage[Stage changed files]
  Stage --> Commit[Journal and publish]
```

### Operation protocol

1. Serialize session operations. Flush editor bindings, capture versioned changes, reject concurrent stale plans. Probe header before switching profile. Validate all required plugins and catalog keys. For cross-profile open require clean transition and ability to restore the previous profile. Merge never switches.
2. Decode structural records independent of global resolution. Create identity tables for all additions and aliases before dereferencing links. Resolve bundles, payloads, dependencies then custom changes in profile context. Keep UI notifications suspended during apply. Plugins with unavoidable global access need a reversible checkpoint or explicit unsupported result.
3. Commit only after validation, using rollback state including removed keys, links, settings and plugin state. Restore on any apply error. If rollback cannot be guaranteed, do not enter apply. Replace tabs and published location last. Notify once on dispatcher.
4. On save, clear only captured revisions still current after durable success. Autosave never advances baseline. Maintain binary writer independent of YAML and folder IO. Extract shared invariants from both into the adapter. New features require a preservation and export test for each provider before release.
