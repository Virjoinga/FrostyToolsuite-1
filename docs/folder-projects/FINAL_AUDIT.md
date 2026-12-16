# Windows integration audit • 17 December 2026

The local feature/folder-based-projects working tree builds and passes the automated Windows suite. The review base is 1.0.7 at eae6b79. Windows work continues the transferred implementation at 63db9c6. Keep the working tree changes and new files together for review. No upstream submission, release or merge has been made.

## Scope and review map

| Requirement | Implementation and evidence |
|---|---|
| 1. Research | Chapters 00–06 describe the baseline. The active [architecture](ARCHITECTURE.md), [binary evidence](BINARY_COMPATIBILITY.md) and source supersede historical findings. Chapters 07–16 informed the decisions and checks below. |
| 2. Toolchain | [Build-Windows.ps1](../../Tests/Build-Windows.ps1) and the project compatibility workflow reproduce the solution build and tests. Visual Studio 2026 Community, MSVC 14.51.36231 and SDK 10.0.403 were used locally. |
| 3. Ownership | The [register](IMPLEMENTATION_STATUS.md) records four workers and integration ownership. The lead reviewed the combined changes and reran the build, installed-game checks and compatibility suite. |
| 4. Shared state | FrostyPlugin/FrostyProject.cs coordinates ProjectState snapshots, ProjectCatalog validation, restoration, change notification and ProjectPlugins. AssetManager remains the editor's live catalog. |
| 5. Single file | Projects/Binary and LegacyProjectReader cover historical DB and binary inputs. Current output uses the existing v16/v17 grammar. The normal path remains independent of YAML. See D and E below. |
| 6. Folder | Projects/Folder persists game-relative changes, metadata, attachments and plugin records under [schema 1](PROJECT_FORMAT.md). Opening and saving need no intermediate binary project. |
| 7. EBX | Projects/Yaml, FrostySdk/IO/EbxWriter.cs and the binary verifier preserve graph identity and typed data. The [YAML specification](YAML_SPECIFICATION.md) documents limits. EbxXmlWriter and SkeletonImportFromXml retain the separate XML workflow. |
| 8. Editor | MainWindow.Projects and MainWindow.Recovery handle format selection, location, watchers and recovery. New defaults to single file. Tests/WindowsEditor covers real WPF command paths and recovery. See the [user guide](USER_GUIDE.md). |
| 9. Save As and merge | ProjectMergePlanner and Project Merger share validation and keep destination settings and format. All four Save As and merge combinations passed. Linked assets still require judgement during conflict resolution. |
| 10. Git | Folder storage compares content and hashes on disk. Tests/ProjectCompatibility/GitTests.cs exercises independent clones, disjoint edits, merge and stale writes. |
| 11. Recovery | FolderSaveTransaction checks staging ownership and recovery conflicts. SingleFileProjectStorage checks SHA-256 even with unchanged size and time. Tests cover interruptions, corrupt data, sharing violations and failed conversions. |
| 12. Plugins and mods | AssetManager clears superseded deltas and protects imported bases. FrostyModWriter and the optional handler interface distinguish raw replacements from deltas. Production MeshSet, InitFS, localization and table handlers passed. The distributed mod grammar and Mod Manager remain unchanged. |
| 13. Scale | Digest caching cut median unchanged save time from 1,697 to 1,532 ms and allocation from 257.1 to 126.3 MiB on the [annotated fixture](PROJECT_FORMAT.md). Repairville figures appear below. |
| 14. Regressions | Tests/ProjectCompatibility, OriginalProject, WindowsBaseline and WindowsEditor cover the [A–H matrix](COMPATIBILITY_MATRIX.md). The installed-game and original-client tests require private local inputs. |
| 15. Compilation | The baseline failed with MC3074 and 956 warnings. FrostyEditor.slnx now uses Plugins/EmitterBuild to compile the pinned emitter source with current references. Both submodule pins are unchanged. The SDK uses MessagePack 3.1.12 to address NU1902. |
| 16. Handoff | [Testing](TESTING.md) includes commands, environment and measurements. The original Windows handoff and numbered research remain historical records. |
| 17. Scope | Tests used isolated copies. The final three working inputs matched the original SHA-256 values before cleanup. No private samples, game caches, keys or mod outputs belong in the change set. |
| 18. Acceptance | The automated evidence supports local review. [Known limits](KNOWN_ISSUES.md) and the [interactive checklist](WINDOWS_VALIDATION.md) remain part of release acceptance. |

## Build and regression evidence

The clean x64 Release - Final solution build had zero errors and 827 warnings. Comparison by filename, diagnostic code and message found no new C# warnings. The final incremental solution run after the resource import fix reported 419 warnings and zero errors. The test runner, WPF smoke tests, Git collaboration test and six independent original codec reads passed. SDK sweeps covered 10,047 BFN, 4,059 PVZ1 and 4,760 PVZ2 synthetic graphs. The suite also exercises a 100,000-integer array, shared and cyclic references, malformed inputs, DB v1–8, binary v9–17 and skeleton XML under fr-FR. These synthetic version cases do not establish coverage of every historical producer.

| Case | Observed outcome |
|---|---|
| A and B | Both round trips passed on installed BFN and GW2 projects, including Repairville. |
| C | Paired synthetic mods matched byte for byte. Three Repairville exports each measured 152,991,624 bytes. SHA-256 differed with resource order. ModComparison resolved the manifest payloads and matched all 8,611 records while retaining ordered actions. |
| D and E | Original BFN Windows assemblies reopened a direct save and a folder-first conversion. Exports matched at 8,486 and 5,931 bytes. The original GW2 reader failed even its own control. |
| F | Both conflict choices passed on fixtures. All four installed merge pairs passed on two BFN and one GW2 project. All 8,612 Repairville records matched the pre-save merged export for each pair. |
| G | All 11,938 Repairville file timestamps survived an unchanged save. One title edit wrote one 915-byte file. Separate tests checked isolated EBX edits, rename, revert and external edits. |
| H | Seven real v16 projects passed. A separate BFN v14 project references a boxed float beyond its payload and was rejected. No value was invented. |

Repairville's extended run took 5.27 s for binary open, 69.98 s for initial folder save, 15.82 s for the unchanged check, 28.85 s for reopen and conversion, 13.85 s for warm reopen and 14.03 s for a title edit. Peak working set was 1,978,900,480 bytes. Content verification still scales with project size even when the write set is small.

## Decisions and remaining risk

- The proposed architecture uses the existing facade and operation snapshots. Project Merger no longer maintains a second parser. The two RES lookup APIs now share update logic. Project EBX order uses the writer's actual slot mapping. This fixed 26 changed EBX payloads found during a real merge regression.
- Folder discovery avoids a tracked global index. A missing half-pair fails validation. A complete deletion on a fresh checkout requires Git history to distinguish intent. Stable local graph IDs and canonical comparisons limit churn. Comments on a rewritten document can be lost.
- Conversion checks representability before replacement. The frozen binary grammar cannot store every folder field. Unsupported text, metadata, graph or handler data can prevent conversion. Retain the source. A trusted plugin's private side effects fall outside catalog rollback.
- Original GW2 behavior and the malformed v14 input remain negative results. No evidence establishes a safe way to recover the missing data. Broader historical samples, third-party plugins and generated SDKs remain unverified.
- The remaining Windows checks include interactive file pickers, shell integration, profile changes, restart recovery, plugin editing and in-game deployment with a disposable setup. No game was launched or modified. Hardware power loss, actual disk exhaustion, network or sync-drive races and hosted CI were not tested. Mod record equivalence alone does not prove game behavior.
