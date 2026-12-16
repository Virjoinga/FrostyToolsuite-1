# Filesystem And Git

[Research index](00-Research-Summary.md) · 1.0.7 @ eae6b79b73

## Proposed managed tree

```text
Repairville/
  project.yaml
  .gitignore
  .gitattributes
  EBX/Gameplay/ExampleSkeleton.yaml
  RES/Meshes/ExampleMesh.res
  RES/Meshes/ExampleMesh.meta.yaml
  CHUNK/10000000-0000-4000-8000-000000000003.chunk
  CHUNK/10000000-0000-4000-8000-000000000003.meta.yaml
  Bundles/<escaped-parent>/<escaped-bundle>.yaml
  CustomAssets/<handler>/<stable-key>.yaml
  CustomAssets/<handler>/<stable-key>.bin
  ModSettings/settings.yaml
  ModSettings/icon.bin
  ModSettings/screenshot-0.bin
  .frosty/
```

Store only modifications. Ordinary EBX metadata lives with graph. Plugin deltas may point to bounded companions. RES and CHUNK are exact stored bytes, independent of their metadata. Settings reference optional raw image files by slots 0–3. Preserve image bytes and type, using .png only for verified PNG. Bundles contains new definitions. Membership changes belong to affected records. No full base asset list.

| Document | Required data for reconstruction |
|---|---|
| Common | Schema, kind, original logical key, added flag, payload mode, bundle names, userData when applicable, typed links where supported. Distinguish none from empty binary. |
| RES | Name/RID/type and added metadata (16 bytes as hex), modified metadata separately nullable, originalSize, SHA1, stored payload or ModifiedResource key. |
| CHUNK | GUID, added H32, firstMip and current H32 even without data, superbundle names, SHA1, logical offset/size, range start/end, addToChunkBundle. |
| Custom | Handler ID, project codec version, key or section scope, order if required, payload path, length and SHA-256. Keep entire legacy plugin section if indivisible. |
| Settings | Title/author/category/version/description, selection and link if present, optional icon and four indexed nullable screenshot names. |
| Integrity | Include digest and byte count of every binary in its owning metadata. Validate game SHA independently from file integrity. For external binary changes require explicit reimport/update before export. |

### Discovery and collaboration

Prefer deterministic enumeration of known roots and strict extension/pair rules. A tracked global index duplicates keys, changes on unrelated work and causes conflicts. A local disposable path→identity/hash cache accelerates scans. Rebuild on schema/profile/SDK/handler change, branch switch or inconsistent entries. Fail on orphan metadata, missing required payloads, duplicate keys and unresolved Git LFS pointer files. A completely missing pair cannot be distinguished from intentional revert on a clean checkout without another record. Compare to previous local inventory and Git change list, require explicit confirmation for deletions during live reload. For stronger detection consider optional release inventory generated outside normal saves. Avoid pretending a cache is authoritative.

Two users modifying distinct EBX normally change one file each. Editing a RES changes its pair. Avoid tracked save counters, last editor or global digest churn. After Git merge, validate logical keys, renames, references, new bundle definitions and binary pairs. Never accept a syntactically valid graph as proof of a valid merge. Keep author naming and conflict rules independent of locale.

### Path algorithm

Use Frostbite slash segments for hierarchy, retain exact name in metadata. Reject absolute paths, empty, dot/dot-dot, drive, UNC/device, alternate stream and backslash traversal. Encode literal percent, invalid/control characters, trailing dots/spaces and reserved device basenames including extensions with reversible UTF-8 percent encoding. Reserve internal names. Compare normalized paths by NFC and ordinal ignore-case plus actual filesystem checks. Use deterministic identity digest suffix for collisions or overlong segments. Allocate aliases consistently for all colliding records, plan explicit moves, never pick the first directory enumeration winner. For long paths use a short hash shard under the same kind with logical name intact. Preflight actual absolute path and staging suffix length even on long-path-enabled hosts.

Resolve paths under an opened root with separator-boundary checks. Reject escaping links and reparse points at every component and validate opened file identity before replace. Never follow project-supplied external file paths. Handle case-only renames via intermediate managed name. For renamed assets publish new names and remove prior owned files in same transaction. Never prune unowned files or VCS metadata.

### Transaction and crash model

1. Acquire exclusive writer lock in ignored .frosty directory. Other editors may inspect read-only. Recheck canonical target and baseline hashes. Lock does not control external editors or Git, so verify preconditions again before each replace. On network shares require tested replace and locking semantics or fail safely.
2. Build plan from dirty revisions plus baseline key difference including removals. Stage on same volume. Verify hashes, schema and references, reserve disk for rollback copies. Persist and flush journal containing old/new paths, generation, operation order, digests and prior contents or backup locations. Ensure backup is durable before replacing any file.
3. Replace each owned file atomically where supported, move new files into place and quarantine removals. Manifest last when changed. Write and flush commit marker only after read-back verification. No filesystem-wide atomicity promised. Readers must refuse a pending journal. Keep recovery backup until verified. Defer cancellation after first replace to controlled rollback.
4. On reopen with unfinished journal, inspect hashes before touching files. Roll back in reverse if uncommitted, finish cleanup if committed. Never clobber unexpected third-party bytes. Quarantine ambiguous states for explicit recovery. Fault-inject at every boundary including stale locks, access denied, disk full and power loss. On success clear captured revisions only.
5. Single-file provider can independently stage sibling, validate and replace with backup. Keep legacy read/write grammar, no folder journal, watcher or YAML requirement. Existing delete/move gap [FrostyPlugin/FrostyProject.cs L457–475](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostyPlugin/FrostyProject.cs#L457-L475) is a separate reliability change.

Use watcher events as hints. Debounce multi-file saves, ignore own committed hashes, re-enumerate after overflow or branch change. Compare content fingerprints on explicit reload and before publishing. Keep cache local under ignored .frosty/cache or user-local profile store. Put rotating complete recovery sets outside Git tree.

### Suggested project-local Git files

```gitignore
/.frosty/
/Cache/
*.tmp
*.swp
*.bak
```

```gitattributes
*.yaml text eol=lf
*.res binary
*.chunk binary
*.bin binary
*.png binary
```

For large teams optionally replace selected binary lines with `*.chunk filter=lfs diff=lfs merge=lfs -text` and equivalent RES or path-specific rules. Require LFS installed and fetched in participating clones before editing. Avoid blanket LFS dependency for small projects. Track manifest, settings, definitions, assets, plugin envelopes and both Git files. Never commit proprietary game dumps, SDKs, autosaves, secrets or caches. See [Git attributes](https://git-scm.com/docs/gitattributes), [Git LFS](https://git-lfs.com/) and [Windows naming rules](https://learn.microsoft.com/windows/win32/fileio/naming-a-file).
