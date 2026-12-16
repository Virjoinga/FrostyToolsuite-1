# Reproduce the implementation checks

Start in the root of Virjoinga/FrostyToolsuite-1 on `feature/folder-based-projects`. Use a disposable worktree for builds. Confirm the remote and base with `git remote -v`, `git rev-parse HEAD`, `git merge-base HEAD 1.0.7` and `git submodule status`. Fetch the pinned baseline commit if using a shallow checkout. For the complete solution run `git submodule update --init --recursive`. The affected managed targets below do not depend on the two submodules.

## Toolchain and restoration

The active editor targets net10.0-windows. Install a current x64 .NET 10 SDK. The executed environment used 10.0.405 and MSBuild from that SDK. Check `dotnet --info`, `dotnet --list-sdks`, `dotnet nuget list source` and `dotnet nuget locals global-packages --list`. On Linux the test runner resolves the SDK's LZ4 imports to the system liblz4.so.1 (Debian package liblz4-1). On Windows it copies the fork's existing native LZ4 DLL. Use a fresh process for each profile because the generated assemblies share a CLR identity.

For a temporary Linux installation see the [original bootstrap commands](13-Build-And-Test-Environment.md). NuGet restore runs as part of each build. The feature adds YamlDotNet 16.3.0 to FrostyCore and the test runner. The runner explicitly references the compiled DLLs to avoid loading the WPF dependency graph. It does not modify desktop runtime requirements. Confirm YamlDotNet.dll is present in the editor output or ThirdParty directory.

If network access is restricted, provision an approved local NuGet feed with the exact packages including transitive dependencies and matching WindowsDesktop reference pack. Preserve the SDK version. On an online host, restore the same targets with a new NUGET_PACKAGES directory and copy the resulting .nupkg files to that feed. Use `--source /absolute/path/to/feed` on each build. The offline comparison runs here used `-p:NuGetAudit=false` with a prepopulated feed. Run online auditing separately before release, including the pre-existing MessagePack advisory identified in chapter 13. No audit setting is changed in the projects or CI.

## Windows x64

From PowerShell 7 in the repository root, run these commands with the pinned baseline in Git history. Use a normal case-insensitive Windows checkout.

```powershell
git submodule update --init --recursive
./Tests/Build-Windows.ps1
```

The script finds x64 MSBuild with vswhere, checks Windows Script Host, restores packages, and builds the complete Release - Final x64 solution. It then runs the production-provider tests, three SDK sweeps, local Git collaboration, WPF lifecycle checks and original-reader comparison. Use `-BuildOnly` for compilation alone. Installed game and Windows baseline tests are separate since they need private local inputs. Use the [baseline instructions](../../Tests/WindowsBaseline/README.md) for D and E. The original editor itself can be built separately even if the historical emitter project fails.

## Linux or Windows with Bash

Use Bash on Linux or the [PowerShell equivalent in CI](../../.github/workflows/project-compatibility.yml) on Windows. Keep the final slash on SolutionDir. Do not use the default Debug configuration for production DLLs.

```bash
set -euo pipefail
for p in FrostyEditor/FrostyEditor \
    Plugins/FrostyProjectMerger/ProjectMerger \
    Plugins/BlueprintEditorPlugin/BlueprintEditorPlugin \
    Plugins/MeshSetPlugin/MeshSetPlugin \
    Plugins/TestPlugin/TestPlugin \
    Plugins/SkeletonImportFromXmlPlugin/SkeletonImportFromXmlPlugin \
    Plugins/FsLocalizationPlugin/FsLocalizationPlugin
do
    dotnet build "$p.csproj" -c 'Release - Final' -m:1 -p:Platform=x64 \
        -p:EnableWindowsTargeting=true "-p:SolutionDir=$PWD/"
done
dotnet build Tests/ProjectCompatibility -c Release -m:1
runner=Tests/ProjectCompatibility/bin/Release/net10.0-windows/ProjectCompatibility.dll
dotnet "$runner" --sweep
dotnet "$runner" --pvz1 --sweep
dotnet "$runner" --pvz2 --sweep
# Additional original-code test on Linux
bash Tests/OriginalProject/compare.sh
```

Each suite exits with an error on assertion failure. Expect a final PASS per sweep and six successful original reads in compare.sh. To shorten iteration omit --sweep on BFN or PVZ1. The PVZ2 mode always runs the sweep. The comparison script accepts extra dotnet build options and prints the path of its isolated artifacts. No user projects or game installation are read. Do not distribute original SDKs or real project content as test artifacts.

- [Program](../../Tests/ProjectCompatibility/Program.cs) loads the matching bundled SDK, initializes the real TypeLibrary, and selects the suites. [GraphTests](../../Tests/ProjectCompatibility/GraphTests.cs) checks pointers, boxed values, XML export, malformed data and arrays. [FolderTests](../../Tests/ProjectCompatibility/FolderTests.cs) exercises the filesystem, including a failed multi-file update, recovery and out-of-band edits.
- [LegacyTests](../../Tests/ProjectCompatibility/LegacyTests.cs) and [BinaryTests](../../Tests/ProjectCompatibility/BinaryTests.cs) exercise historical versions, malformed/truncated data, strict conversion and backups. [Independent baseline](BINARY_COMPATIBILITY.md) compares with the unmodified source.
- [IntegrationTests](../../Tests/ProjectCompatibility/IntegrationTests.cs) invokes the post-profile load step used by FrostyProject.Load and the real facade for save, merge, rollback and export. [PluginTests](../../Tests/ProjectCompatibility/PluginTests.cs) registers production handlers via a test-only registry setup without WPF discovery. It checks localization, MeshSet shader block offset tables and two InitFS records. It verifies the mod reader's resource table and payloads, as well as byte equality.

## Execution record

| Check | Linux result |
|---|---|
| Unmodified editor at eae6b79 | 93 warnings, zero errors, 32.91 s |
| Feature editor rebuild | 93 warnings, zero errors, 43.97 s. Incremental rebuild after the shader offset guard also passed. |
| Individual plugin builds with already-built dependencies | ProjectMerger 2 warnings, BlueprintEditorPlugin 12, MeshSetPlugin 4, TestPlugin 2, FsLocalizationPlugin 2. Zero errors. |
| Release test runner | Zero errors and warnings |
| Synthetic default-object round trips | PVZ1 4,059, PVZ2 4,760, BFN 10,047. All passed. |
| Project and handler scenarios | See [matrix](COMPATIBILITY_MATRIX.md). Paired exports byte equal. Standard mod length varies with random GUIDs and compression. The combined MeshSet, InitFS and localization fixture gave 918 bytes. |
| BFN 100,000-int sample | 1,629,133 YAML bytes. One shared-host run took 375 ms write and 607 ms read. See [folder timings](PROJECT_FORMAT.md) for the separate 2,000-asset sample. No production performance guarantee. |

The editor warning count includes existing missing rule sets and compiler diagnostics. Timings include varying machine and cache load. Compare regressions on the same machine with repeated samples.

## Complete solution and Windows validation

The Linux build of FrostyEditor.slnx failed at MSB3202. The project and its other files are split between directories differing only in capitalization (PVZBundleManagerPlugin and PvZBundleManagerPlugin). In a disposable copy, fixing just the solution reference left a missing Manage.png. Combining both directory trees and adjusting the path in that copy reproduced three baseline failures. Mod Manager requires ResolveComReference (MSB4803), FrostyShaders requires the Visual C++ target files (MSB4278), and the separate emitter plugin could not resolve FrostyDockablePanel in XAML (MC3074). The solution and submodules were left unchanged during the Linux phase.

For the full build use a case-insensitive Windows checkout with Visual Studio capable of .NET 10 and .slnx, desktop .NET and C++ workloads, Windows SDK, .NET Framework 4.8 targeting pack for older components and registered Windows Script Host COM support. In x64 Developer PowerShell run `MSBuild.exe FrostyEditor.slnx /restore /m:1 "/p:Configuration=Release - Final" /p:Platform=x64`. Record exact VS and toolset versions. Follow [Windows acceptance](WINDOWS_VALIDATION.md) including D, E and H before release. The hosted workflow is configured for managed validation on pull requests or manual dispatch. The cloud phase did not execute a hosted run or a full Windows build.

## Native Windows results

On 2026-12-17 the working tree based on 63db9c6 built with Visual Studio 2026 Community, MSVC 14.51.36231 and .NET SDK 10.0.403. The unmodified eae6b79 solution and the transferred feature both failed with MC3074 in the pinned emitter project. Its net48 project expects old DLLs at the repository root and copies to a fixed drive. The solution now builds the same source and theme through Plugins/EmitterBuild against current project references. Both submodule pins remain unchanged. The full x64 Release - Final build completed with zero errors. A clean solution build emitted 827 warnings, including MSB8029 from building shaders in the temporary checkout. The unmodified baseline had 956 warnings and one error. Comparing source filename, diagnostic code and message found no new C# warnings. MessagePack and its annotations were updated together to 3.1.12. NU1902 no longer appeared in the feature build.

A disposable STA host loaded the copied editor App and initialized its WPF resources. Startup discovery found 36 managed assemblies including ProjectMerger, BlueprintEditorPlugin and ScalableEmitterEditorPlugin. Native assimp.dll was skipped. The host constructed MainWindow for Garden Warfare with nine command bindings and the default SingleFile project. Substituting a fresh folder project and refreshing the title showed [Folder]. The persistent WindowsEditor test also invokes the folder menu, Ctrl+N and Close, checks Save As selection and cancellation state, nested command exclusion, both watchers and snapshot rotation. It does not operate native file pickers or exercise every plugin after profile selection.

The three sweeps above passed 10,047 BFN, 4,059 PVZ1 and 4,760 PVZ2 graphs. Regression coverage includes duplicate YAML dependencies, recovery conflicts, Windows sharing violations, and assembly identities. MeshSet, InitFS, localization and weapon table handlers produced identical synthetic mods from both formats. Expanded fixtures cover installed renames, raw replacements, transient edits and bundle membership. The BFN XML test imports and exports a skeleton under fr-FR. The Windows original reader passed six cases.

Run from the repository root after building the solution and Release runner. The optional installed-game test indexes the game in a disposable directory, changes a bone name in memory, saves a binary, converts through a folder and back, verifies the edit after each reopen and compares all three mod exports. It does not install or launch mods.

```powershell
& ./Tests/OriginalProject/compare.ps1
$runner = 'Tests/ProjectCompatibility/bin/Release/net10.0-windows/ProjectCompatibility.dll'
dotnet $runner --pvz1 --game 'C:\Program Files\EA Games\Plants vs Zombies Garden Warfare'
```

Garden Warfare head 127228 passed with three identical 2,516-byte exports. The test uses the bundled SDK and a headless editor session. See [Windows validation](WINDOWS_VALIDATION.md) for outstanding interactive checks.

Garden Warfare 2 head 407422 also passed with three identical 11,396-byte exports. For an existing project, supply the matching configured editor directory and a trusted project copy after the game path. BFN uses the existing profile key in memory. The harness copies any matching cache to a temporary directory and registers the production localization, InitFS, shader and BFN legacy handlers. Use a cache compatible with the installed game. The harness deletes its temporary workspace on completion.

```powershell
dotnet $runner --pvz2 --game $gw2Root $editorDirectory $gw2ProjectCopy
dotnet $runner --bfn --game $bfnRoot $editorDirectory $bfnProjectCopy --matrix
```

Append `--matrix` to an installed sample command for a second folder round trip and all four merge pairs. The test adds an independent skeleton edit from the installed game, checks identity and project settings on reopen and compares each saved merge export to the pre-save merged export. Allow several GB of temporary space for caches and multiple copies.

### Existing projects and Repairville

Seven real v16 projects passed, one GW2 and six BFN including Repairville. A separate BFN v14 input failed during the first read. Its 42,096-byte EBX declares a boxed float at byte 42,344. The reader refused the out-of-range access. This input remains unresolved. No missing field was synthesized.

Repairville used game head 809574 and a 161,634,730-byte input. Initial strict conversion paired detached objects of the same type by position and rejected a reordered table. The verifier now uses the actual writer order. Project saves now keep same-type object order in both ordinary writes and strict conversions. A merge regression reproduced 26 changed EBX payloads when only strict conversion used stable ordering. The ordinary writer still traverses new references. The runtime mod writer uses the original SDK ordering.

| Operation | Observed |
|---|---|
| First binary open after game initialization | 4.5 to 5.7 s across runs |
| Initial folder save | About 40 to 46 s |
| No-op including inventory check | 15.9 s, 11,938 file timestamps unchanged |
| Folder reopen and binary conversion | 30.2 s |
| Warm folder reopen | About 12 s including preceding mod comparison |
| Single title edit | 12.8 s, one 915-byte file rewritten |
| Peak process working set | 1,534,001,152 bytes |

These are local diagnostic observations with parallel work, not isolated benchmarks. All three exports measured 152,991,624 bytes. Whole-file SHA-256 differed. Relative to the input export, 2,616 record positions differed for the folder and 2,612 for the converted binary. Only EBX, RES and CHUNK records moved. ModComparison used FrostyModReader to compare header fields, serialized metadata and resolved payload hashes for all 8,611 records, ignoring physical offsets and manifest indices. Every record matched, including ordered bundle memberships. The ordered sequence of other record types matched. This does not establish deployment equivalence.

### Extended installed-game matrix

The extended Repairville run timed warm open and the title edit independently. Initial open took 5.27 s, first folder save 69.98 s, unchanged save and inventory 15.82 s, and reopen plus binary conversion 28.85 s. The second folder export matched all 8,611 records with 2,614 differing positions. All four merge combinations preserved the independent skeleton change after reopening. Each export matched all 8,612 records in the pre-save reference, with 2,616, 2,612, 2,613 and 2,614 differing positions respectively. Warm open took 13.85 s. A title edit wrote one 915-byte file in 14.03 s. Peak working set for the expanded process was 1,978,900,480 bytes. The smaller BFN and GW2 samples also passed the extended matrix. Times vary under concurrent builds and scans.

The final Windows suite also tests switching from a handler delta to a raw import and editing that replacement through the resource API by name and RID. It decodes the compressed CAS block to check the resulting value and checks that a delta-only serializer cannot replace a full import.

### First restart after SDK generation

The default WindowsEditor test stages the PVZ1 SDK under TmpProfiles with no Profiles directory. It checks SDK installation and loading, then formats a DirectoryNotFoundException through the crash reporter. This reproduced the first-restart failure before the fix.

For a local BFN regression, build Release - Final and run the following from the repository root with the actual game directory. The editor output must already contain the local PVZ3.key and a generated PVZ3SDK.dll under TmpProfiles or Profiles. The optional -BfnSdk argument selects another SDK for comparison.

```powershell
./Tests/WindowsEditor/Run.ps1 -BfnGame $gameDirectory
```

The disposable WPF host runs the splash data loader, string loaders, plugin startup actions and editor commands. It uses a private configuration and cache. It checks that an incomplete PvZ network registry scan does not create a bundle cache. This test does not operate the interactive profile picker or SDK generator.

### BFN SDK generation and embedded descriptors

ClassesSdkCreator loads patch descriptors first. Each distinct GUID is registered before checking for an existing class layout. This retains patch precedence and keeps the separate embedded descriptor fallback. The default WindowsEditor test cross-references a synthetic base and patch pair with different sizes and a class absent from both tables. It verifies both IDs, their order, the patch size and the embedded class mapping.

For the installed-game check on BFN head 809574, the editor's SDK generation stages ran in an isolated output tree against a running game. The fresh assembly contained 4,775 unique GUID-to-class mappings, exactly matching both the older working installation and the bundled 1.0.7 SDK. All 4,562 prior mappings remained intact. The 213 additions are base GUIDs for classes with patch layouts. Compare TypeInfoGuidAttribute values by class across assemblies, checking for duplicate GUIDs. Compare the type names, inheritance, field and property signatures and their metadata separately from the GUID attributes. These matched the pre-fix generated SDK.

The fresh SDK read an embedded CameraIntegerAsset with a synthetic DefaultValue of 1234567. The BFN sweep passed 10,047 graph round trips. The WindowsEditor run with -BfnGame and -BfnSdk reported the same 11 assets with missing exports as the older working SDK. All 17 extra type-resolution failures disappeared. Only the synthetic descriptor test runs automatically without a game.

### YAML diagnostics

FolderTests checks malformed manifests, settings, bundle lists, EBX graphs and metadata sidecars. It verifies paths, parser locations, duplicate keys, missing values, indentation errors, invalid field types and preservation of the rejected file. WindowsEditor opens a manifest with an unterminated quote and checks that the dialog and error log identify the same file and location while the active project remains unchanged.

Batch tests corrupt six documents simultaneously, including a manifest and a paired graph and sidecar. Repairing the manifest leaves five errors. Restoring all six files allows the same storage instance to load successfully. WindowsEditor checks that the dialog count and individual log entries match before and after repairing a manifest. IntegrationTests checks that rejected loads and imports preserve unsaved settings, project binding and live asset identity.
