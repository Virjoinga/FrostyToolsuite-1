# Dual-format implementation

The editor owns one active [FrostyProject](../../FrostyPlugin/FrostyProject.cs). The editable state stays in the fork's AssetManager, custom managers and ModSettings. [ProjectState](../../FrostyPlugin/Projects/ProjectState.cs) is an operation snapshot. It shares graph and byte references for the duration of the operation and uses portable names, GUIDs and RIDs. Do not edit live graphs from another thread while a project task is running.

```mermaid
flowchart TD
  UI[Editor, recovery, Project Merger] --> P[FrostyProject]
  P --> C[ProjectCatalog]
  C <--> A[AssetManager]
  C <--> H[ProjectPlugins]
  C <--> S[ProjectState]
  S <--> B[SingleFileProjectStorage]
  S <--> F[FolderProjectStorage]
  F <--> Y[ProjectEbxYaml]
  F <--> T[FolderSaveTransaction]
  S --> M[ProjectMergePlanner]
  M --> C
  P --> W[FrostyModWriter]
  W --> A
  W --> H2[Existing mod handlers]
```

## Boundaries and invariants

- [MainWindow.Projects](../../FrostyEditor/Windows/MainWindow.Projects.cs) and [MainWindow.Recovery](../../FrostyEditor/Windows/MainWindow.Recovery.cs) handle user decisions, dialogs, scheduling and view refresh. The WPF task window waits for the operation and propagates exceptions. The static operation lock serializes load application, saving, merge and export across sessions sharing global managers. The editor uses dispatcher autosave and skips busy windows. Third-party threads must still cooperate.
- The factory is a private method on FrostyProject. Loading probes the profile before interpreting SDK data. A project directory resolves to project.yaml. Selection of a provider never triggers conversion. LoadState calls [ProjectCatalog.Replace](../../FrostyPlugin/Projects/ProjectCatalog.cs) after decoding. Validation checks identities and cyclic asset links. EBX pointer cycles remain legal. Installation proceeds in order through bundles, identities, renames, payloads, links and custom records. On failure the catalog reapplies its previous snapshot, including added entry references and dirty flags. A rollback failure is reported separately.
- [Binary storage](../../FrostyPlugin/Projects/Binary/SingleFileProjectStorage.cs) uses [historical DB](../../FrostyPlugin/Projects/LegacyProjectReader.cs) migration for v1–8 and a bounded [binary reader](../../FrostyPlugin/Projects/Binary/BinaryProjectReader.cs) for v9–17. The [writer](../../FrostyPlugin/Projects/Binary/BinaryProjectWriter.cs) emits v16 or v17 for renames, keeping section order and binary EBX. A temporary sibling, flush, stale-file checks and replace protect the last saved file. See [binary evidence](BINARY_COMPATIBILITY.md). The YAML codec is never invoked for ordinary single-file I/O.
- [Folder storage](../../FrostyPlugin/Projects/Folder/FolderProjectStorage.cs) uses discovery, separate metadata and payload files, and a private journal. See [format](PROJECT_FORMAT.md) and [graph specification](YAML_SPECIFICATION.md). YamlDotNet events carry explicit scalar and collection shapes. The codec reads generated fields directly, allocates typed instances before fixing pointers and restores ordered SDK tables using [EbxGraphAccess](../../FrostySdk/IO/EbxGraphAccess.cs). XML import and export remain separate.
- Save As captures the active state and writes a separate destination. The active location changes only on successful write. Conversion to binary round-trips graphs in memory and checks their identity mapping with [BinaryGraphVerifier](../../FrostyPlugin/Projects/Binary/BinaryGraphVerifier.cs). Binary readers may renumber internal indices. Project serialization keeps a stable order within each internal type group, including ordinary saves after import. Verification links each source instance to its actual output slot before checking fields and pointer identity. Runtime mod EBX keeps its existing sort. The original project remains on disk. Detached recovery writes keep the binding and dirty flags. A normal binary save records the current time. Normal folder saves keep the manifest timestamp stable.
- [ProjectMergePlanner](../../FrostyPlugin/Projects/ProjectMergePlanner.cs) combines snapshots. The destination retains its settings, identity and provider. Matching nonzero game heads and profiles are required. Colliding payloads follow the chosen overwrite policy, including payload-specific links. Membership-only changes are combined. Conflicting GUIDs, names, definitions or incompatible bundle operations fail. Cross-format imports check the receiving codec before installation. The binary check uses a null output stream. No conversion file is used.
- [ProjectPlugins](../../FrostyPlugin/Projects/ProjectPlugins.cs) preserves the custom action handler API. [ProjectSections](../../FrostyPlugin/Projects/ProjectSections.cs) indexes known legacy and InitFS records for merging. Opaque third-party sections require their handlers. Missing or conflicting unknown records are rejected if they cannot be consumed or combined safely. ModifiedResource instances must belong to a registered handler's assembly. After installation or rollback, payload notifications refresh subscribers such as the localization editor. The InitFS fix keeps ownership of the shared stream with the caller.
- Both formats export through [FrostyModWriter.WriteProject](../../FrostyPlugin/IO/FrostyModWriter.cs). The project facade validates representability and publishes the completed mod from a temporary sibling. It does not read a binary project to export a folder. Built-in delta handlers implement the optional IModifiedResourceActionHandler marker. Raw replacements bypass these delta handlers while other plugins retain existing dispatch. Renamed installed EBX deltas use the game name. A transient-only edit on an existing asset can still export membership without replacing its installed payload. The distributed mod layout and Mod Manager are unchanged.

Both AssetManager.ModifyRes entry points resolve to the same import logic. A raw replacement clears a prior delta. Subsequent resource edits must supply a complete replacement because a delta against the installed game cannot reconstruct the imported base. A missing full serializer raises an error before replacing the edit.

## Implementation choices relative to the research

The project facade retains the existing public surface and adds a format constructor, SaveAs and Merge. The separate IProjectMergeHost interface avoids changing IEditorWindow. The old duplicate plugin parser was removed. The folder writer compares content on every save to detect in-place edits even when a plugin misses a dirty notification. No background catalog mutation, mandatory conversion, central versioned index, file association for arbitrary YAML or new game database is required.
