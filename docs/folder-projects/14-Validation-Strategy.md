# Validation Strategy

[Research index](00-Research-Summary.md) · 1.0.7 @ eae6b79b73

## Acceptance model

Use two isolated builds from this fork, original `eae6b79b73a115a5ac4eeed70add3fd7d5977d2e` and candidate, with separate user directories and matching plugin binaries, profile, Head, SDK and compression libraries. Record versions, locales, input hashes and log diagnostics. Never regenerate expected values with candidate alone. Keep baseline fixtures immutable. Run negative tests on copies in bounded processes. These are proposed tests.

### Compatibility matrix

B = single .fbproject. F = folder root or manifest. Every row runs edit, undo where available, revert, normal save, autosave, reload, Save As, merge as destination and mod export after reopen. For first save verify chosen target and subsequent Save preserving that choice.

| Entry | Save | Save As B | Save As F | Import B | Import F | Export |
|---|---|---|---|---|---|---|
| Default New | B | B→B | B→F | B→B | F→B | B |
| Explicit New B | B | B→B | B→F | B→B | F→B | B |
| Explicit New F | F | F→B | F→F | B→F | F→F | F |
| Open B v16 or v17 | B | B→B | B→F | B→B | F→B | B |
| Open historical B | B current grammar | B→B | B→F | B→B | F→B | B |
| Open F manifest | F | F→B | F→F | B→F | F→F | F |
| Open F root | F | F→B | F→F | B→F | F→F | F |
| Recovery copy B or F | Confirm target first | either→B | either→F | B→current | F→current | current |

Save As arrows are source→new target. Import arrows are incoming→unchanged destination kind. Export column denotes input to identical .fbmod writer. Also run historical B as merge source. Repeat by menu, toolbar, keys, recents, command line, association where supported and single-item drop. Ensure canceled or invalid transitions do not reset the working set. Older editor only needs to read B and existing Manager only consumes mods.

| Scenario | Procedure and required oracle |
|---|---|
| A | B→F→B, reopen each step and compare to baseline snapshot including linked-only and renamed assets. Original file hash unchanged. |
| B | F→B→F in fresh roots. Compare all typed records and payloads. Verify canonical YAML stabilization after any internal ID remap. |
| C | Export B and F both live and after fresh process reopen. Compare to unmodified B export, parse mods independently and deploy using unchanged Manager. |
| D | Original B→updated editor Save B→original editor. Compare metadata, graph, references, modifications, export and edit/save again. |
| E | New F→Save As B→original editor. Include rename v17 and separate no-rename v16 fixture. Verify original can edit and export. |
| F | Run all four import arrows with independent, identical, conflicting and incompatible changes. Verify destination format/path, revision changes, conflict log, saved result, source hash, cancellation and idempotence. |

### Precise comparison rules

- Hash each input before/after. Byte-compare deterministic writes with identical timestamps, ordered catalog and plugin environment. Binary tests otherwise locate variable fields through parsing. Normalize only expected modified ticks and separately assert timestamp policy. Head, creation time and settings are checked, never broadly stripped. Compare counts, identities, field presence, order where meaningful, all metadata and exact stored bytes. No trailing unknown content. Test repeated saves without edits.
- EBX oracle traverses roots and all nodes. Build injective matching by exported GUID and retained internal ID where possible, otherwise constrained graph isomorphism using type, ordered edges and field values. Verify inverse match to catch duplicated aliases. Compare array order, object order where required, pointer kind, file/instance GUIDs, reference semantics, dependencies, exact numeric bits including NaNs, null/empty distinction, inherited and transient fields. Test initial edit after load so derived refCounts matter.
- Mod oracle compares magic/version/profile/Head, six strings, icon and indexed screenshots, all resource kinds, names, added/inline flags, handler IDs, userData, bundle/superbundle additions, sizes, SHA, RID, type, meta, chunk ranges and mips. Validate offsets, lengths and indexes before dereferencing. Compare payload bytes and dedup relationships. If manifest positions differ compare resolved references and preserve order for handlers. Allow compression variance only with documented codec difference, independently validated hashes and identical decompressed runtime data. Preserve opaque deltas byte-exact. Check original Manager recognizes, applies and can remove each mod.

### Fixture suites and failure injection

| Suite | Coverage |
|---|---|
| Binary | DB v1–8 where obtainable, magic v9–17 each, unknown/future, mismatched profile/Head, v14 CHUNK gate, legacy deterministic GUID migration, old V2 selection, missing game entry and unsupported tails. Keep separate corpora of real artifacts and constructed boundary tests. No assumption every annotated version has a valid fixture. |
| Graph | Profiles 2/4/5/6, shared and embedded types, patch variants, empty and multiple roots, GUID/name/empty TypeRef, primitive and boxed arrays, structs, hidden/read-only/transient, shared targets, self and mutual cycles, broken pointers, unknown descriptors, float extremes, Unicode, NUL, 31/32/33-byte strings and integer bounds. |
| Asset | EBX additions and aliases, duplicate path/GUID/RID, RES raw vs delta, modified vs added metadata, CHUNK payload vs membership only, linked texture chains, mesh shader depot, legacy collectors, multiple fs stubs, localization, mixed custom handlers, SDK mismatch and missing plugin. |
| UI and XML | All unsaved decisions including nested picker cancellation, repeated New/Open, timer restart, title, presence, paths with periods, recent pruning, mod validation, binary data-only/full asset imports, bulk XML and standalone YAML (including the current extension behavior), skeleton XML import and SVG workflows. |
| YAML | Cross-locale deterministic emission, reordered mapping, duplicate IDs/keys, doubled aliases, tags, multiline strings, invalid UTF, oversized counts, missing fields, malformed edits, unknown versions, SDK type denial, Git conflict markers, clean and dirty reload. |
| Filesystem | Read-only, full disk, short write, missing pair, missing LFS object, rename and deletion, case-only and Unicode collision, reserved and long names, traversal and junctions. Kill before and after each journal flush/replace. Reopen twice. Require entire prior or next generation and retain third-party edits. |
| Concurrent | Timer racing Save As, export while dirty, stale transaction, external edit between scan and commit, watcher overflow, two writers, process death and branch checkout. Never acknowledge unsaved changes or publish mixed state. |
| Scale | Empty, 1, 65535, 65536 and 100000-element arrays, separate grouped instance overflow, large RES/CHUNK, thousands of assets. Record chapter 12 metrics. Modify one field and assert no unrelated tracked file hash or mtime changes. |
| Plugins | Original third-party binaries where available, optional adapter absent, callback failure/dirty side effect, reordered section, handler version mismatch, missing type, opaque byte preservation and export disabled when unresolved. |

### Repairville rehearsal

Only on an authorized local Windows copy with BFN installation. Record actual Head, PVZ3SDK metadata, plugin list, asset counts, custom data, sizes, free disk and original project SHA-256 privately. Start with baseline reopen and export, note existing warnings. Work in isolated copies. Run A–F, repeated cold/warm tests, large array edit, independent collaborator branches, conflict and crash recovery. Compare mod resources and exercise representative game content with original Manager. Publish aggregate metrics and redacted failures only. Require zero unexplained state differences and no new baseline regressions. Mark unavailable fixture cells untested, never passed.
