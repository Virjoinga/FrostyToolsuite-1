# Compatibility and evidence

The table combines synthetic tests and local Windows results. Headless tests bypass WPF dialogs and profile startup. The live adapter uses production AssetManager and compiled providers with a small catalog. [Windows checks](WINDOWS_VALIDATION.md) remain separate.

| Operation | Single-file | Folder |
|---|---|---|
| New, first save, probe, load, edit and normal Save | Pass, default constructor | Pass, explicit format |
| Save As to another single file | Pass | Pass for representable changes |
| Save As to another folder | Pass | Pass, separate destination |
| Import a single file, keep current or use incoming | Pass | Pass |
| Import a folder, keep current or use incoming | Pass | Pass |
| Detached recovery and reopen | Pass | Pass, including slot reuse |
| Backup and failure paths | Replace and .bak tested | Journal, rollback and conflicts tested |
| Incremental file writes | Whole file replacement | Unchanged timestamps and single-asset edits tested |
| Export using FrostyModWriter | Pass | Pass with equal bytes in paired fixtures |
| Native WPF, drag and drop, recent list, associations and scheduled recovery | WPF commands and disk watcher passed, shell interaction pending | WPF commands and disk watcher passed, shell interaction pending |
| Original 1.0.7 client | Headless v16/v17 and original BFN Windows assemblies | Requires explicit Save As to binary for that client |

## Scenario evidence

| ID | Executed coverage | Outstanding evidence |
|---|---|---|
| A | Binary → folder → binary. Live PVZ1 graph, linked RES and CHUNK, mod metadata, images. Deterministic pointer fixture and independent v16/v17 fixtures reproduce bytes. Installed GW2 and BFN copies including Repairville passed. | Broader profiles and generated SDKs |
| B | Folder → binary → folder with semantic assertions after each reopen, including Repairville resource comparison. Failed conversions leave original location, dirty state and destination intact. | Game-specific codecs and plugin combinations |
| C | Synthetic fixtures produced identical mod bytes. Repairville exports differed in record order but all 8,611 records and resolved payloads matched. The MeshSet, InitFS and localization fixture also parses the resource table and verifies payloads. | Real game deployment, compression across platforms, resource order on larger catalogs |
| D | Baseline-produced v16/v17 → feature reader and writer → original reader in a headless process. Original BFN Windows assemblies matched the 8,486-byte export. | Original GW2 reader failed its own control. |
| E | A fresh independent folder was converted into each binary version and read by the original v16 and v17 code. Original BFN Windows assemblies matched the 5,931-byte export. | Original GW2 graph issue remains. |
| F | Four source and destination pairs, both choices for overlapping payloads, unique resources, format retention, save and reopen. Additional InitFS merge tests. All four pairs passed on two BFN projects including Repairville and one GW2 project with an independent skeleton edit. | Complete third-party suite and historical custom-handler combinations |
| G | Content and last-write-time checks, edits with no dirty signal, two Git clones, clean merge, stale-save rejection, Git ignore and attribute checks, rename and deletion, conflict and journal tests. | Concurrent editors on NTFS, forced shutdown and physical disk exhaustion |
| H | Repairville on BFN head 809574, five more BFN v16 projects and one GW2 v16 project passed. A separate v14 file has invalid boxed offsets. | Interactive deployment in a disposable installation |

Additional tests cover DB v1–8 migration, v9–17 binary grammar, 100,000-element arrays, malformed input, shared and circular pointers, XML export and skeleton import under fr-FR and canonical YAML sweeps. See [testing](TESTING.md) and [binary evidence](BINARY_COMPATIBILITY.md).

## Comparison rules

Compare unchanged attachments, compressed payloads, custom envelopes and deterministic fixtures byte for byte. For normal binary saves account for the modified tick field. Compare game head, creation time, all settings, image slots, names, membership and links by logical identity. For EBX compare graph isomorphism rooted at the same exported IDs, pointer targets, significant list order, reflected field values and floating-point bits. An internal numeric index may change under the binary writer. For mods produced with different valid orderings, match resources by kind, logical identity and occurrence. Compare header, profile, game head, settings, flags, handler, sizes, dependencies, memberships, metadata and manifest-resolved payloads. Inspect decompressed EBX graphs if codec or compression outputs differ. An unexplained missing resource, edge or field is a failure.
