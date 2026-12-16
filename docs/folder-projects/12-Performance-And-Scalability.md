# Performance And Scalability

[Research index](00-Research-Summary.md) · 1.0.7 @ eae6b79b73

## Cost model and measurements

Let N be catalog entries, C persisted changes, D changed records since last successful save, F managed files and B payload bytes. Separate profile setup from project work. These estimates assume bounded links and ordinary lookup costs. Recursive linked dirtiness and sorting can dominate.

| Operation | Binary baseline from source | Folder proposal |
|---|---|---|
| Cold open | Sequential stream with per-blob allocation, eager graph materialization and existing profile reset | Enumerate F, open many files and parse YAML, likely more metadata IO. Resolve same catalog and graphs. |
| Save | Repeated catalog traversal and full changed payload rewrite, roughly N + B plus graph processing | Full first save. Subsequent work D and changed bytes plus reconciliation. Full integrity scan still scales with F and bytes read. |
| Memory | Game/index state plus live changes, temporary EBX MemoryStream/ToByteArray and custom buffers | Same live state plus per-asset typed events, file inventory and bounded staging. Whole-project DOM or cloning every payload would multiply peak. |
| Export | Manifest retains payload references, generates compressed EBX | Same writer and materialization requirement. Folder incremental savings do not imply faster export. |

`GetDirtyCount`, `Reset`, Enumerate methods scan catalogs and linked getters recurse [FrostySdk/Managers/AssetManager.cs L490–547](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostySdk/Managers/AssetManager.cs#L490-L547) [FrostySdk/Managers/AssetManager.cs L1217–1230](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostySdk/Managers/AssetManager.cs#L1217-L1230) [FrostySdk/Managers/Entries/AssetEntry.cs L91–133](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostySdk/Managers/Entries/AssetEntry.cs#L91-L133). `Save` enumerates additions and payloads separately and buffers EBX [FrostyPlugin/FrostyProject.cs L185–257](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostyPlugin/FrostyProject.cs#L185-L257) [FrostyPlugin/FrostyProject.cs L275–325](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostyPlugin/FrostyProject.cs#L275-L325). V2 traversal uses a list with RemoveAt(0) and temporary per-array buffers [FrostySdk/IO/EbxWriter.cs L1190–1205](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostySdk/IO/EbxWriter.cs#L1190-L1205) [FrostySdk/IO/EbxWriter.cs L1981–2027](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostySdk/IO/EbxWriter.cs#L1981-L2027). Manifest holds objects [FrostyPlugin/IO/FrostyModWriter.cs L16–68](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostyPlugin/IO/FrostyModWriter.cs#L16-L68). Object count limits differ from array length.

### Executed microprobe only

Debian Cloud overlay filesystem, .NET SDK 10.0.405, Release console, YamlDotNet 16.3.0 net8 assembly, one process, Stopwatch, one small parser warmup. Precreated 3,000 flat files using File.WriteAllText with `key: "001"` then `values: [1, 2, 3]`, LF after both. Each pass timed Directory.GetFiles, then sequential ReadAllText plus Parser.MoveNext to exhaustion (42,000 events). Separately parsed a prebuilt `values: [0, 1, …, 99999]` LF string (688,899 chars, 100,009 events). GC.GetAllocatedBytesForCurrentThread delta for the latter was 34,408,176 bytes per run, not resident peak.

| Milliseconds | 1 | 2 | 3 | 4 | 5 | Median |
|---|---:|---:|---:|---:|---:|---:|
| Enumeration | 3.92 | 1.62 | 1.63 | 1.71 | 1.57 | 1.63 |
| Read and parse small files | 94.46 | 49.41 | 52.69 | 51.16 | 41.16 | 51.16 |
| Parse one large array | 211.98 | 50.73 | 46.59 | 40.97 | 40.30 | 46.59 |

Warm filesystem, synthetic text, no validation, SDK binding, writer, disk flush or Windows antivirus. These figures cannot predict Repairville or establish a speedup. No real project timings were measured.

## Safe scaling sequence

1. Establish correctness with eager manager population. Keep SDK generation, type caches, profile changes, WPF and callbacks serialized. Per-cache locks [FrostySdk/IO/EbxReaderV2.cs L22–43](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostySdk/IO/EbxReaderV2.cs#L22-L43) do not make App, TypeLibrary or plugin graphs thread-safe. Permit bounded parallel reads, hashing and detached event parsing only after deterministic tests. Apply in stable declaration order, cancel remaining tasks on invalid state.
2. Maintain dirty revision sets, baseline key inventory and reverse linked-owner map. Invalidate removed/renamed keys, changed payload metadata and affected links. Reconcile after unknown plugin operations and manual external edits. Compare canonical bytes only for candidates. Skip unchanged writes, even if dirty was toggled. A no-op folder save must preserve file content and mtimes.
3. Cache parsed metadata only with matching content digest, schema, profile Head, SDK descriptors and plugin versions. File size and mtime are hints. Never treat caches as recovery truth. Resolve identity and external dependency indexes before hydration. Lazy load only after auditing `HasModifiedData`, enumeration, editors, revert, handler and export expectations. A null Data field can hide a modification. Prefer staged streaming before proxies.
4. Benchmark cold/warm profile and project separately, graph decode, YAML emit, validation, hash, commit, export, peak working set, GC allocations, opened/written files and bytes. Run single change, 1%, all, no-op and revert cases at 10/1,000/10,000 assets. Track p50/p95 on fixed Windows hardware with disk, antivirus, SDK and cache status. Use baseline distributions to agree regression budgets before release.
