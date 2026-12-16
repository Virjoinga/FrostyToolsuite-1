# Folder project format, schema 1

A folder project is a set of files rooted at `project.yaml`. The editor reconstructs the same game-relative changes used by single-file projects. A folder does not include the game's catalog, SDK or an intermediate `.fbproject`.

The implementation lives in [FolderProjectStorage](../../FrostyPlugin/Projects/Folder/FolderProjectStorage.cs), [ProjectMetadata](../../FrostyPlugin/Projects/Folder/ProjectMetadata.cs), [ProjectPathMap](../../FrostyPlugin/Projects/Folder/ProjectPathMap.cs) and [FolderSaveTransaction](../../FrostyPlugin/Projects/Folder/FolderSaveTransaction.cs). This document describes the implemented format. The numbered research chapters provide design history.

## Layout

```text
Repairville/
  project.yaml
  .gitignore
  .gitattributes
  EBX/Gameplay/Example.yaml
  EBX/Gameplay/Example.meta.yaml
  RES/Meshes/Example.res
  RES/Meshes/Example.meta.yaml
  CHUNK/<guid>.chunk
  CHUNK/<guid>.meta.yaml
  Bundles/changes.yaml
  CustomAssets/000000-legacy.bin
  CustomAssets/000000-legacy.meta.yaml
  ModSettings/settings.yaml
  ModSettings/icon.bin
  ModSettings/screenshot0.bin
  .frosty/
```

Empty asset directories may be absent. The manifest, settings and bundle document are required. Files with suffixes `.yaml`, `.bin`, `.res` and `.chunk` under the six managed roots are reserved for project records. Unpaired files cause an error. Keep unrelated files outside those roots.

## Manifest and metadata

```yaml
format: "frosty-folder"
schema: 1
profile: "PVZBattleforNeighborville"
gameHead: 12345
createdTicks: "638500000000000000"
modifiedTicks: "638500000000000000"
```

The numbers are illustrative. Ticks use .NET DateTime semantics, matching the binary project timestamp representation. The initial saved or converted timestamp is preserved across ordinary folder saves to avoid a shared manifest edit on every change.

Metadata files are UTF-8, LF, with one mapping containing scalar values or sequences of scalars. Keys must be unique and recognized. Unknown schema versions, anchors, tags, aliases and merge keys are rejected. Metadata documents are bounded to 16 MiB. The writer quotes text and 64-bit numbers, and uses invariant decimal for numeric fields. Boolean values are lowercase. The [EBX graph schema](YAML_SPECIFICATION.md) is independent.

- `ModSettings/settings.yaml` stores title, author, version, category, selectedCategory, description and link. Optional icon and screenshot0 through screenshot3 keys store uppercase hexadecimal SHA-256 digests of same-named .bin files. Image bytes are unchanged.
- `Bundles/changes.yaml` stores added superbundle names in superBundles and added bundle definitions as parallel ordered lists names, parents and types. Entries with the same index form one definition. Types are SDK BundleType names. Preserve the order because runtime bundle indices depend on insertion order.
- `CustomAssets/` holds ordered, zero-padded handler records. Each metadata file contains type, version, count and sha256. Its .bin file includes the handler key and the original native payload. A record may carry multiple sections if an old stream cannot be split safely.
- Each asset has a .meta.yaml sidecar with kind (ebx, res, chunk), logical name, added, userData, bundles, removedBundles, links and payload. Each link uses the first colon to separate type and name. CHUNK names are canonical lowercase GUIDs. The file hierarchy preserves the game's naming where portable.
- EBX includes id, transientOnly and optional originalName. A graph payload is stored in a sibling .yaml file. This separation lets an ordinary graph edit change just one tracked file. A custom payload is a plugin delta in .bin, with its actual handler envelope preserved.
- A custom modification payload uses its original ModifiedResource binary envelope. Its optional customDependencies list preserves separate dependent file GUIDs when the editor supplies them. The original binary project layout has no field for this list.
- RES includes rid, resType, optional addedMeta and resMeta as hex. CHUNK includes id, superBundles, addedH32, h32, firstMip, logicalOffset, logicalSize, rangeStart, rangeEnd and addToChunkBundle. Both store originalSize and the SDK sha1. A binary payload stores exact modified bytes in .res or .chunk, including any native compression. A custom RES uses .bin.
- Every binary payload includes a separate transport sha256 value in its sidecar. A mismatch or missing LFS object blocks loading. No graph digest is tracked, so external text edits do not require rewriting a sidecar. The payload value none records membership or link changes without payload bytes.

## Paths, collaboration and recovery

Use Frostbite slash-separated logical names. Empty, traversal, backslash, absolute and drive paths are rejected. The writer escapes Windows device names, leading dots, trailing space/dot, percent signs, control characters and invalid characters. Very long paths and ambiguous .meta endings use a SHA-256 stem under _long. Case-insensitive collisions fail without committing a change. A case-only rename may keep the prior spelling on disk. Reparse points and symbolic links in managed paths are refused. Platform limits on the chosen root still apply.

Fresh projects get Git defaults unless the files already exist. A local .frosty/.gitignore also protects untracked transaction files when the root ignore file is user-managed. If your own .gitignore exists, add `/.frosty/` manually. Keep YAML as LF text, store .res, .chunk and .bin as binary, and optionally use Git LFS for selected binary patterns. Fetch LFS objects before opening the project. A clean checkout uses discovery, with no tracked global asset index. Removing a complete asset pair in Git represents a revert. Review deleted files before accepting a merge, because an entirely absent pair cannot be distinguished from an intentional removal in a new checkout.

Frosty checks file SHA-256 fingerprints against the open session before saving. Reload to resolve external changes. The provider serializes all candidate graphs on each requested save because plugins can mutate live objects without raising dirty notifications. Writes compare hashes and stage only changed bytes. The provider hashes existing files to detect even same-length edits made with unchanged timestamps. It still enumerates the project and serializes metadata during save. Metadata with identical parsed fields retains its previous formatting and comments. Changed YAML can be reformatted and lose comments.

The .frosty directory contains an exclusive writer lock, same-volume staging files, and a journal of changed files. Each replacement is verified against the baseline immediately before publication. The manifest is published last, followed by another full inventory check before the journal is marked committed. Reopening after an interruption rolls back pending changes using per-file backups. Unexpected third-party content blocks rollback. Preserve the complete directory, including .frosty, before resolving an interrupted save manually. The last transaction backup records changed files only. Use full editor recovery snapshots or Git history for point-in-time restores.

A multi-file update has no filesystem-wide atomic visibility. Do not run checkout, merge, sync or external edits during save. Use independent local working trees and local filesystems with reliable file locking and replace semantics. NTFS behavior and physical power loss need dedicated Windows validation.

## Provider timing sample

One synthetic Linux .NET 10 Release run after the folder tests, using a temporary console linked to the provider sources, measured the following times. The test used the Battle for Neighborville SDK, 1,000 SkeletonAsset graphs with one bone name each and 1,000 RES buffers of 65,536 pseudorandom bytes each, under a fresh temporary directory.

| Operation | Elapsed |
| --- | ---: |
| Initial Write to a new directory | 10.98 s |
| Read with a warm filesystem cache | 1.01 s |
| Write without changes | 454 ms |
| Edit one bone name, set Dirty and Write | 458 ms |

This measures provider work only. Initial creation flushes more than 4,000 files individually. Subsequent writes check inventory and fingerprints twice, even with just one changed graph. These timings exclude editor, live asset manager and plugin processing. They cannot predict a Windows or Repairville session.
