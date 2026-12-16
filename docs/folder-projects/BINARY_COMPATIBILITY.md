# Single-file compatibility evidence

## Headless comparison with 1.0.7

**Executed on Linux with .NET SDK 10.0.405.** Two independent processes compared the project codecs. The reference process compiled the entire unchanged [FrostyProject.cs](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostyPlugin/FrostyProject.cs#L98-L478) and ModSettings.cs from Virjoinga/FrostyToolsuite-1 at `eae6b79b73a115a5ac4eeed70add3fd7d5977d2e`, using that checkout's compiled FrostySdk, FrostyHash and real AssetManager. The reference project source SHA-256 was `ac8d27854bf77966b54873b00b2ec473260b85f20cb50462955cf1ca46899e04`. Temporary console adapters supplied a synchronous task window, empty plugin registry, zero game head, empty legacy section and no mod export. No WPF UI or installed game ran.

1. Initialize the PVZ.Main_Win64_Retail profile and seed a base superbundle plus an existing EBX entry. Add one blueprint bundle, one RES and one CHUNK. Link EBX → RES → CHUNK. Include the EBX in a bundle, with no changed graph. Rename the EBX for v17 only. Supply mod settings, an icon and a screenshot. Save via the original `FrostyProject.Save`.
2. In a separate process pass the original bytes through the new `SingleFileProjectStorage.Read` and strict `Write` using the same captured ticks and game head. Compare all bytes. Repeat with the compiled FrostyCore providers and a folder write followed by a fresh folder reader between binary read and write.
3. Start the original process again with the base superbundle and original EBX name. Call the original [Load and InternalLoad](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostyPlugin/FrostyProject.cs#L598-L1091). Verify the resolved rename, both links, RES size and data, CHUNK data, H32, first mip, superbundle and screenshot. Require the legacy section to finish at EOF.

| Binary version | Bytes | SHA-256 of both original and rewritten files | Original reader |
| --- | ---: | --- | --- |
| 16 | 454 | `20b74c843ebb2686fc2f1e5d7852fe555ca10d8ecdae07af2c2e82356232f2f1` | Passed both routes |
| 17 | 485 | `751b6b6507063ee5f4353f939a723605148a8d1a2f0b0af45e4db0f56686cf11` | Passed both routes |

Hashes identify this run only. The original writer assigns current timestamps. Regenerate fixtures and compare each output to its own input. Temporary comparison harnesses and generated projects remain outside the repository. The separate folder comparison harness emitted WindowsBase assembly conflict and unused Newtonsoft.Json reference warnings on Linux.

These checks cover the storage boundary for synthetic membership, rename and binary payload records. They do not certify a full original Windows editor session, an EBX graph in that editor, plugin callbacks, native compression or deployment. Repeat scenarios D and E in the original Windows editor with isolated game-backed copies before release.

## Repeatable regression checks

The `--pvz1` compatibility runner exercises [BinaryTests](../../Tests/ProjectCompatibility/BinaryTests.cs) and [LegacyTests](../../Tests/ProjectCompatibility/LegacyTests.cs). In an isolated .NET 10 runner the following passed.

- DB versions 1–8 generated through the SDK's DbWriter, legacy links, signed storage of unsigned metadata, pre-v8 H32 migration, DB upgrade, duplicate and malformed input rejection. A synthetic PVZ1 SkeletonAsset exercised v6 stored CAS blocks and v7 direct EBX. These tests do not exercise native decompression.
- Independent binary fixtures for versions 9–17, including v11 custom handler padding, bundle lists, RES metadata and CHUNK mip transitions. Versions 16 and 17 reproduced the fixture bytes exactly.
- Atomic replacement, backup preservation, conflicting external modification, truncated input, invalid metadata and rejected conversions.
- A real generated PVZ1 SkeletonAsset type with a synthetic 100,000-item hierarchy. Before the final-array padding correction, element 99,999 decoded as zero. After correction the strict graph comparison and every element passed. The lower-profile project reader now runs its parsing constructor. The old passthrough overload skipped the header.

## Representability checks

A nonzero CHUNK `originalSize` cannot be encoded in [the original CHUNK grammar](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostyPlugin/FrostyProject.cs#L382-L429). The [mod writer](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostyPlugin/IO/FrostyModWriter.cs#L187-L211) reads that field separately from logical size. Both ordinary saves and strict conversion reject it. Normal game CHUNK edits populate logical size. The writer also rejects unsupported new superbundles, bundle removals and mod page links. The selected category label survives, while its UI list index is reconstructed.

A folder-to-binary conversion checks the decoded EBX graph before replacement. It permits internal renumbering with a bijective mapping, checks exported GUIDs and shared references, and rejects unsupported graph or text changes. The baseline narrow-string reader maps individual bytes to characters. Strict conversion therefore refuses non-ASCII project strings. The updated ordinary binary path reads and writes UTF-8 and accepts older single-byte input when UTF-8 decoding fails. Binary conflict checks use file size, modification time and SHA-256, including for historical DB files. A same-length edit with a restored timestamp still blocks replacement. Folder storage checks each managed file independently.

## Repeat the independent original-code comparison

After the Release build of the compatibility runner, run `./Tests/OriginalProject/compare.ps1` in PowerShell on Windows or `bash Tests/OriginalProject/compare.sh` on Linux. These scripts extract the pinned sources from Git into a new temporary directory and build the original SDK, Hash and project codec there. [Adapters](../../Tests/OriginalProject/Adapters.cs) supply synchronous task execution, default settings, an empty legacy section and an empty plugin registry. They fail on unsupported calls. No source file from the old editor is patched. The feature process runs [OriginalComparison](../../Tests/ProjectCompatibility/OriginalComparison.cs).

A separate executed run passed six original reads. For each of v16 and v17 the direct and through-folder paths compared all bytes with the original writer. The third route generated a fresh synthetic folder without an input binary and wrote a 402-byte v16 or 433-byte v17 file. The original reader recovered the expected EBX membership or rename, linked assets, CHUNK metadata, RES data and screenshot. See [testing](TESTING.md) for prerequisites. This runner deliberately uses no real gameplay content.

The native PowerShell run on Windows x64 with .NET SDK 10.0.403 also passed all six original reads. Direct and through-folder outputs matched every byte of the respective original v16 (454 bytes) and v17 (485 bytes) outputs. The folder-first output sizes were 402 and 433 bytes. The unmodified SDK built with zero errors and reported the existing MessagePack 3.1.8 advisory. The comparison host built with zero warnings and errors. These checks used the headless harness and synthetic fixtures.

## Original Windows assemblies with installed games

[WindowsBaseline](../../Tests/WindowsBaseline/README.md) runs separate processes with verified editor, core and SDK assemblies and an invisible WPF owner. On BFN head 809574 the original reader recovered three modifications after a direct feature save of a real project. Its 8,486-byte mod matched byte for byte. A separate folder-first skeleton edit converted to binary reopened with one modification and a matching 5,931-byte mod.

On GW2 the original reader failed to recover the modified graph even when the original writer produced the control. This remains a failed original-client check. Changing the frozen layout would not repair an installed reader. The feature reader passed the GW2 project matrix on head 407422. Keep the source and use the updated reader for these graphs.
