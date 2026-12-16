# Windows handoff for dual-format Frosty projects

**Historical cloud handoff.** See the [Windows audit](FINAL_AUDIT.md) for current results. The following instructions describe the state at transfer. The feature is implemented and has passed Linux cross-builds and headless regression tests. Windows release approval is still open. Use a fresh checkout, keep an unmodified comparison build, and test on copies. Leave `1.0.7` untouched.

| Reference | Value |
|---|---|
| Authoritative fork | https://github.com/Virjoinga/FrostyToolsuite-1 |
| Implementation branch | `feature/folder-based-projects` |
| Baseline, confirmed on the fork | `1.0.7` at `eae6b79b73a115a5ac4eeed70add3fd7d5977d2e` |
| Research, included in feature history | `ad7c71526523dfdf88c2ed0ae0461d1e873f029e` |
| Implementation | `ba93bf159dd704a0068e72736d4bf084f5f7eda9` |
| Last tested source, duplicate test import removed | `703d1b88aad4b93ea82e21c36b3faec6006f5528` |
| Migration snapshot | The next commit adds this handoff only. Compare `git rev-parse HEAD` with the final SHA delivered with the bundle or published branch. |

## Objective and scope

Keep single-file `.fbproject` as the permanent default and introduce independently readable and writable folder projects. Users should be able to edit, save, convert on request, merge and export the same supported data in either format. The folder format should preserve the Frostbite hierarchy, support external EBX editing and minimize Git diffs for projects the size of Repairville. Preserve historical readers, the fork's v17 renames, plugins, XML workflows, mod deployment and the distributed binary formats. No project conversion should occur on open or ordinary Save.

The numbered research chapters describe the baseline and original proposal. For current behavior use [architecture](ARCHITECTURE.md), [folder layout](PROJECT_FORMAT.md), [EBX schema](YAML_SPECIFICATION.md), [user guide](USER_GUIDE.md) and [implementation ownership](IMPLEMENTATION_STATUS.md).

## 1. Transfer safely

Use **one** of these paths in PowerShell 7. The examples assume `C:\src\Frosty` and `C:\src\Frosty-baseline` are unused. Change both paths consistently if needed. Avoid OneDrive, junctions and case-sensitive directories. Install Git for Windows first. Long paths are easier to manage with a short root.

### If the feature branch is published

```powershell
$repo = 'https://github.com/Virjoinga/FrostyToolsuite-1.git'
$branch = 'feature/folder-based-projects'
git ls-remote --exit-code --heads $repo "refs/heads/$branch"
if ($LASTEXITCODE) { throw 'Feature ref unavailable. Use the migration bundle.' }
git clone --branch $branch $repo C:\src\Frosty
if ($LASTEXITCODE) { throw 'Clone failed' }
Set-Location C:\src\Frosty
```

### If using the migration bundle

Use `Frosty-Windows-handoff.bundle` from the migration response. The earlier `Frosty-dual-format.bundle` predates this document. The new incremental bundle includes all changes since the pinned baseline, including research, CI and tests. It requires the baseline Git object. Do not use a shallow clone. Save the bundle outside the checkout. Compare the printed SHA-256 with the accompanying checksum before importing.

```powershell
$repo = 'https://github.com/Virjoinga/FrostyToolsuite-1.git'
$branch = 'feature/folder-based-projects'
$bundle = Join-Path $HOME 'Downloads\Frosty-Windows-handoff.bundle'
Get-FileHash -Algorithm SHA256 $bundle
git clone --branch 1.0.7 $repo C:\src\Frosty
if ($LASTEXITCODE) { throw 'Base clone failed' }
Set-Location C:\src\Frosty
git bundle verify $bundle
if ($LASTEXITCODE) { throw 'Check bundle integrity and baseline availability' }
git bundle list-heads $bundle
git fetch $bundle "refs/heads/$branch"
if ($LASTEXITCODE) { throw 'Bundle import failed' }
git switch -c $branch FETCH_HEAD
if ($LASTEXITCODE) { throw 'Stop and inspect the existing local branch' }
```

### Verify either path and make the baseline worktree

```powershell
$base = 'eae6b79b73a115a5ac4eeed70add3fd7d5977d2e'
$tested = '703d1b88aad4b93ea82e21c36b3faec6006f5528'
git remote -v
git status --short --branch
git rev-parse HEAD
if ((git branch --show-current) -ne $branch) { throw 'Wrong branch' }
git merge-base --is-ancestor $tested HEAD
if ($LASTEXITCODE) { throw 'Missing tested source' }
git diff --stat $tested HEAD
git diff --check $base HEAD
if ($LASTEXITCODE) { throw 'Review diff diagnostics' }
git submodule update --init --recursive
if ($LASTEXITCODE) { throw 'Submodule checkout failed' }
git submodule status
git worktree add --detach C:\src\Frosty-baseline $base
if ($LASTEXITCODE) { throw 'Check the baseline location' }
git -C C:\src\Frosty-baseline submodule update --init --recursive
```

At handoff, the diff from the tested source should contain only this file. The emitter and shader-data submodules are pinned at `927db03ba25d4bef0527a118f5d4c1f85df1779c` and `134046c76725da3c3b702bcd5ca8a1e7a423bcec`. Fetch them separately from their configured remotes. No compiled outputs, NuGet cache, credentials, installed games or personal projects are included in the migration delta.

## 2. Install and verify the Windows toolchain

Use x64 Windows with Visual Studio 2026, its Developer PowerShell environment, .NET desktop development, Desktop development with C++, MSVC v145 and a Windows SDK 10.0. The shader project selects v145. Install .NET 10 x64 SDK and Windows Desktop runtime, .NET Framework 4.8 targeting pack for the emitter plugin, and Windows Script Host COM support for `IWshRuntimeLibrary` in Mod Manager. Full solution builds need Visual Studio MSBuild with .slnx support. The standalone editor and runner target `net10.0-windows`.

Cloud used .NET SDK 10.0.405. NuGet restores pinned project references including YamlDotNet 16.3.0, Newtonsoft.Json 13.0.4 and HashifyNET 7.1.1. Leave native libraries and plugin paths intact. Tests use the three existing PVZ SDK assemblies and copy the Windows LZ4 DLL. The editor requires the matching game installation, SDK, caches, descriptors, profile-specific codecs and plugins for real projects. Follow [environment research](13-Build-And-Test-Environment.md) for offline dependency acquisition. Recheck the pre-existing MessagePack 3.1.8 advisory with online NuGet auditing.

```powershell
Set-Location C:\src\Frosty
git --version
dotnet --info
dotnet --list-runtimes
dotnet nuget list source
dotnet nuget locals global-packages --list
Get-Command MSBuild.exe
MSBuild.exe -version
Get-Command cl.exe
Test-Path 'Registry::HKEY_CLASSES_ROOT\WScript.Shell'
```

## 3. Build in execution order

Run the following from x64 Developer PowerShell. These are Windows procedures to execute locally. Cloud used the corresponding dotnet cross-build with Windows targeting enabled. Keep the trailing separator on SolutionDir for dependency copy targets. Build the baseline first and save logs outside both worktrees.

```powershell
$ErrorActionPreference = 'Stop'
$logs = 'C:\src\Frosty-logs'
New-Item -ItemType Directory -Force -Path $logs | Out-Null
function Build-FrostyManagedTargets([string]$root, [string]$label) {
    Push-Location $root
    try {
        foreach ($p in @(
            'FrostyEditor/FrostyEditor',
            'Plugins/FrostyProjectMerger/ProjectMerger',
            'Plugins/BlueprintEditorPlugin/BlueprintEditorPlugin',
            'Plugins/MeshSetPlugin/MeshSetPlugin',
            'Plugins/TestPlugin/TestPlugin',
            'Plugins/FsLocalizationPlugin/FsLocalizationPlugin'
        )) {
            $name = Split-Path $p -Leaf
            dotnet build "$p.csproj" -c 'Release - Final' -m:1 -p:Platform=x64 -p:EnableWindowsTargeting=true "-p:SolutionDir=$root/" "-bl:$logs\$label-$name.binlog"
            if ($LASTEXITCODE) { throw "Build failed for $label $p" }
        }
    } finally { Pop-Location }
}
Build-FrostyManagedTargets 'C:\src\Frosty-baseline' 'base'
Build-FrostyManagedTargets 'C:\src\Frosty' 'feature'
Set-Location C:\src\Frosty
Get-ChildItem FrostyEditor\bin\Release\Final -Filter YamlDotNet.dll -Recurse
Get-ChildItem FrostyEditor\bin\Release\Final\Plugins -Filter *.dll
```

Each `dotnet build` restores dependencies. Build the editor and plugins first because the runner references the deployed binaries. Then run all tests before diagnosing any separate solution problems.

```powershell
dotnet build Tests\ProjectCompatibility\ProjectCompatibility.csproj -c Release -m:1
if ($LASTEXITCODE) { throw 'Test build failed' }
$runner = 'Tests\ProjectCompatibility\bin\Release\net10.0-windows\ProjectCompatibility.dll'
dotnet $runner --sweep
if ($LASTEXITCODE) { throw 'BFN tests failed' }
dotnet $runner --pvz1 --sweep
if ($LASTEXITCODE) { throw 'PVZ1 and integration tests failed' }
dotnet $runner --pvz2 --sweep
if ($LASTEXITCODE) { throw 'PVZ2 tests failed' }
```

The separate historical comparison uses Bash and a Linux SDK with liblz4.so.1. From a Linux checkout containing the base commit, follow [Testing](TESTING.md) to build the Release runner, then execute `bash Tests/OriginalProject/compare.sh`. It extracts original sources into a temporary directory. See [original-reader evidence](BINARY_COMPATIBILITY.md) for host substitutions and scope.

Run the full builds independently so that a baseline error cannot hide feature diagnostics.

```powershell
foreach ($label in 'base','feature') {
    $root = if ($label -eq 'base') { 'C:\src\Frosty-baseline' } else { 'C:\src\Frosty' }
    Push-Location $root
    try {
        MSBuild.exe FrostyEditor.slnx /restore /m:1 '/p:Configuration=Release - Final' /p:Platform=x64 "/bl:$logs\$label-solution.binlog"
        Write-Host "$label solution exit code $LASTEXITCODE"
    } finally { Pop-Location }
}
```

Check both exit codes and compare binlogs before proceeding. Keep logs private because they may contain environment details. To start the feature editor with its expected working directory after a successful build, use the following command.

```powershell
$editorDir = 'C:\src\Frosty\FrostyEditor\bin\Release\Final'
Start-Process -FilePath "$editorDir\FrostyEditor.exe" -WorkingDirectory $editorDir -Wait
```

## 4. Implementation review against the goal

| Area | Delivered and architectural decision | Remaining work or limitation |
|---|---|---|
| First-class formats | `FrostyProject` remains the facade. Ctrl+N and New default to binary. New Folder Project is explicit. Save keeps the format. Save As chooses either. Opening a root normalizes to project.yaml. | Verify WPF flows, associations, drag and drop, command line, recents, title, properties, prompts and startup profile changes. No generic YAML association. |
| Common state | `ProjectCatalog` captures and applies changes to the live SDK AssetManager through `ProjectState`. The snapshot borrows graph and payload references. Validation precedes installation. Failure attempts to restore the previous catalog and open-tab entry identities. | Global state requires serialized access. Third-party callbacks can change private state beyond rollback. Test real editor tabs during errors and cancellation. |
| Single file | `SingleFileProjectStorage` reads binary v9–17. `LegacyProjectReader` migrates DB v1–8. Writer emits v16 or v17 for renames, with unchanged grammar, native EBX or custom deltas and replacement backups. Fixes address pre-V2 project reader initialization and final aligned array truncation. | Original Windows application and historical real-world fixtures remain untested. Ordinary saves retain baseline behavior and do not run every strict conversion check. A same-size external edit with restored timestamp can evade binary conflict detection. |
| Folder | `FolderProjectStorage` stores only changes, settings, embedded files, bundle definitions, links and plugin sections. Deterministic paths, UTF-8 YAML, binary RES/CHUNK, checksums, Git defaults and optional LFS support. Discovery avoids a tracked central index. | A missing half-pair fails. Deleting a whole pair before opening looks like an intentional revert. Documented limits include 16 MiB metadata and 256 MiB graph documents. Short writable local roots are recommended. |
| EBX fidelity | `ProjectEbxYaml` works directly with the generated SDK graph. Ordered tables, exported GUIDs, local IDs, shared/circular/null/external pointers, dependencies, TypeRef, boxes, numeric precision and collections have explicit handling. `EbxGraphAccess` restores graph state. XML remains independent. | No universal proof across SDKs. Unsupported fields fail. Topology edits need matching dependency entries and reference counts. Verify transient-only edits, regenerated SDKs and standalone XML import. Parser limits include eight million nodes and depth 128. |
| Conversion | Both providers consume shared snapshots. No intermediate project file is required. Save As publishes the new binding after a successful write. Binary conversion compares graph correspondence, permitting internal ID compaction. | Strict conversion can reject non-ASCII narrow strings, new superbundles, removals, links unsupported by binary, explicit custom dependencies, nonzero CHUNK originalSize and indistinguishable empty optional buffers. Preserve the source. Full parity for these data requires a separate compatibility decision. |
| Merge | Project Merger calls `FrostyProject.Merge` and `ProjectMergePlanner`. Destination settings and format survive. Conflicting payloads use the selected side, compatible memberships are combined, and incompatible identities, profiles or differing nonzero heads fail. | Check mixed conflicts with real dependency chains. The binary-to-folder preflight encodes incoming graphs but does not simulate filesystem path collisions or disk errors. Merge is an in-memory operation. Confirm by saving to a fresh destination and reopening. |
| Plugins and mods | Existing action handlers, binary delta envelopes and `FrostyModWriter` are shared. InitFS stream ownership is fixed. Offset-based MeshSet deltas that finish before EOF must replay exactly. No Mod Manager or distributed mod format change. | Unavailable handlers, conflicting opaque sections and unsupported plugin types can block operations. The old standalone net48 ProjectUpdaterPlugin is outside this solution and still binary-only. New superbundle definitions and removed bundle memberships cannot be exported. Check real texture, mesh, localization and legacy deployments. |
| Integrity | Folder transactions take a lock, compare SHA-256 inventory, stage changed files, journal replacements and roll back interruption. Recovery copies and rotating snapshots preserve active edits. | No filesystem-wide atomic view. Do not edit or switch Git branches during a save. Test NTFS sharing, reparse points, ACL denial, real disk exhaustion, process termination and autosave scheduling. Preserve .frosty for diagnosis. |
| Scale | Only differing files are written. Graph serialization is repeated to catch plugins bypassing dirty flags. No parallel mutation of live SDK data. | No lazy graph loading or reliable dirty-only serialization. Full inventory hashing and array-backed payloads still cost CPU and memory. Profile Repairville before optimizing. |
| Release | Automated runner and `.github/workflows/project-compatibility.yml` cover managed validation. | Hosted CI, complete Windows solution build, real projects and end-user sign-off remain open. |

### Source-level findings to investigate first

1. In `FrostyPlugin/Projects/Binary/BinaryProjectWriter.cs`, `CheckMetadata` and some text/graph checks are conditional on strict conversion. Test a plugin adding dependencies to an already open single-file project. Check for metadata loss on ordinary Save and autosave. The conversion rejection test alone does not prove this case.
2. In `FrostyPlugin/Projects/ProjectMergePlanner.cs`, keep-current can still import independently keyed linked resources. Compare incoming and destination chains where parent and child conflict differently. Test aliases, rename collisions and mixed handler sections before relying on bulk merges.
3. In `FrostyPlugin/FrostyProject.cs`, folder autosave slot reuse reads the previous snapshot first. Test damaged slots, the recovery-copy escape path and large snapshot rotation under memory pressure. For third-party editors, confirm unsignaled edits trigger autosave or an unsaved-changes prompt. Explicit Save can detect changes that a dirty-based timer misses.
4. In `FrostyPlugin/Projects/Folder/FolderSaveTransaction.cs`, check crash points before and after journal publication and before the manifest replacement. If rollback fails or reports a conflicting external writer, preserve all files and avoid overwriting the original session.

These are review risks for follow-up testing. The synthetic checks below cover narrower cases. [Known issues](KNOWN_ISSUES.md) describes operating limits and [the matrix](COMPATIBILITY_MATRIX.md) specifies comparison rules.

## 5. Evidence from Cloud

All compilation below ran under Linux. Windows commands above are proposed local procedures. Managed builds used `Release - Final`, x64 and `EnableWindowsTargeting=true`. The offline feed was supplied through `--source /tmp/nugetlocal -p:NuGetAudit=false`. That path is machine-local. Use a configured NuGet source on Windows.

| Compilation | Result and diagnostics |
|---|---|
| Baseline and feature editor rebuilds | Both 0 errors and 93 warnings. The recorded warning sets matched. A later incremental build after the shader guard passed with 55 warnings. |
| Plugin builds against built dependencies | Zero errors. BlueprintEditorPlugin 12 warnings, MeshSetPlugin 4, ProjectMerger 2, TestPlugin 2, FsLocalizationPlugin 2. |
| Release compatibility runner | Previous audit showed CS0105 for a duplicate FrostySdk import. Removed during handoff. Rebuild passed with 0 warnings and 0 errors. |
| Full solution, unchanged tree | MSB3202 locating PvZBundleManagerPlugin.csproj. The case-sensitive checkout splits PVZBundleManagerPlugin and PvZBundleManagerPlugin. Adjusting only the project path in a disposable copy then produced BG1002 for Resources/Icons/Manage.png. |
| Full solution, disposable copy combining both directory spellings | 223 warnings and 3 errors. MSB4803 for Mod Manager ResolveComReference, MSB4278 for missing Microsoft.Cpp.Default.props, and MC3074 for FrostyDockablePanel in the emitter submodule's Themes/Generic.xaml. These also occurred in baseline diagnostics. No workaround was committed to the solution. |

The recorded editor warnings include MSB3884 (missing MinimumRecommendedRules.ruleset), CA2022, CS0109, CS0169, CS0219, CS0414, CS0649, CS1570, CS1573, CS1574, CS1587, CS8632, SYSLIB0014 and SYSLIB0021. Blueprint also reported CS0108, CS0168 and CS0659. Recheck Windows diagnostics separately, especially NuGet audit output and framework compatibility.

### Rerun during migration

| Scenario | Result |
|---|---|
| SDK graph sweeps | PASS for 4,059 PVZ1, 4,760 PVZ2 and 10,047 BFN synthetic default graphs, 18,866 total. Separate processes avoid assembly identity collisions. |
| Historical and EBX | PASS for synthetic DB v1–8 and binary v9–17 coverage, malformed data, aligned 100,000-element arrays, pointer identity, YAML edits and XML export checks. |
| A and B | PASS for both conversion round trips, both same-format Save As paths, snapshots, backups, failed conversion, rollback and renames. |
| C | PASS for paired byte comparisons. Standard synthetic export was 1,351 bytes in this run. The production MeshSet, InitFS and localization handler fixture produced matching 918-byte mods and verified individual resources. Standard lengths vary across runs. |
| D and E | Six original-reader passes. Each of v16 and v17 accepted direct, through-folder and independently folder-created output. Direct and through-folder cases matched original writer bytes. Original codec runs with headless adapters. |
| F and G | All four import combinations and both payload choices passed. Folder checks cover unchanged timestamps, scoped writes, unsignaled graph edits, rollback, journal recovery, external changes and reverts. |
| H | No Repairville or equivalent user project supplied. Game-backed validation remains outstanding. |

One migration run wrote a 1,629,133-byte BFN YAML sample in 362 ms and read it in 397 ms. The earlier isolated 1,000-graph plus 1,000-RES benchmark measured 10.98 s first save, 1.01 s read, 454 ms unchanged save and 458 ms one edit. These are synthetic results. No Windows or production-scale guarantee follows.

## 6. Local acceptance and next steps

1. Verify the transfer, baseline, submodules and toolchain. Save logs, run the paired builds and test commands above, and separate shared baseline errors from regressions. Check plugin discovery and deployed YamlDotNet before opening projects.
2. Run [Windows acceptance](WINDOWS_VALIDATION.md) on disposable copies. Exercise every menu, shortcut, root/manifest/file open, recent list, association, drag and drop, startup, title, properties, cancellation and reload. Test interrupted saves, external conflicts and the manual rescue path before trying large projects.
3. Execute the four audit cases in section 4. Repeat scenarios A–G in both Windows clients where supported. Open converted v16 and v17 outputs with the untouched 1.0.7 editor. Compare GUIDs, pointer topology, transient data, dependencies, links, memberships, image slots and byte payloads. Keep evidence for each rejection or mismatch.
4. Use matching game builds and real plugins. Exercise texture, mesh, localization, InitFS, legacy, custom sections and XML import/export. Compare mod resources semantically when ordering or compression differs. Deploy both equivalent mods with the original compatible Mod Manager in isolated test profiles.
5. For H, copy Repairville outside the original tree. Record baseline hashes, game head and plugin versions. Measure load, peak memory, initial save, repeated no-op, single-asset save, recovery and export. Verify unrelated files remain unchanged using Git and the inventory helper in WINDOWS_VALIDATION.md. Never use a production original as a save destination.
6. Resolve defects with regression fixtures, rerun the suites and update the status and compatibility matrix. Keep deployment blocked until the Windows and game checks pass. Review changes only on the feature branch.

If Cloud could not publish, the following commands publish the imported branch from a Windows clone authenticated to the fork. Confirm the remote URL first. If Git reports a non-fast-forward, stop and inspect the remote commits. Never force-push or merge into 1.0.7.

```powershell
Set-Location C:\src\Frosty
$branch = 'feature/folder-based-projects'
git remote get-url --push origin
if ((git branch --show-current) -ne $branch) { throw 'Wrong branch' }
git push --set-upstream origin "HEAD:refs/heads/$branch"
if ($LASTEXITCODE) { throw 'Push failed' }
$remoteLine = git ls-remote --exit-code --heads origin "refs/heads/$branch"
if ($LASTEXITCODE -or (($remoteLine -split '\s+')[0] -ne (git rev-parse HEAD))) { throw 'Remote SHA mismatch' }
$remoteLine
```

## 7. Complete migration inventory

Relative to the pinned 1.0.7 tree, the migration adds 65 files and modifies 17. No files were deleted. The list includes all original research and this handoff. Generated outputs and ignored files are excluded. Reproduce with `git diff --name-status eae6b79b73a115a5ac4eeed70add3fd7d5977d2e HEAD`.

### .github

| Change | Repository path |
|---|---|
| Added | `.github/workflows/project-compatibility.yml` |

### FrostyEditor

| Change | Repository path |
|---|---|
| Modified | `FrostyEditor/App.xaml.cs` |
| Modified | `FrostyEditor/Commands/ExportModMenuItemCommand.cs` |
| Added | `FrostyEditor/Windows/MainWindow.Projects.cs` |
| Added | `FrostyEditor/Windows/MainWindow.Recovery.cs` |
| Modified | `FrostyEditor/Windows/MainWindow.xaml` |
| Modified | `FrostyEditor/Windows/MainWindow.xaml.cs` |
| Modified | `FrostyEditor/Windows/ModSettingsWindow.xaml` |
| Modified | `FrostyEditor/Windows/ModSettingsWindow.xaml.cs` |
| Added | `FrostyEditor/Windows/ProjectFormatWindow.xaml` |
| Added | `FrostyEditor/Windows/ProjectFormatWindow.xaml.cs` |

### FrostyPlugin

| Change | Repository path |
|---|---|
| Added | `FrostyPlugin/Controls/ProjectDialogs.cs` |
| Modified | `FrostyPlugin/FrostyCore.csproj` |
| Modified | `FrostyPlugin/FrostyProject.cs` |
| Modified | `FrostyPlugin/Managers/PluginManager.cs` |
| Added | `FrostyPlugin/Projects/Binary/BinaryGraphVerifier.cs` |
| Added | `FrostyPlugin/Projects/Binary/BinaryProjectReader.cs` |
| Added | `FrostyPlugin/Projects/Binary/BinaryProjectWriter.cs` |
| Added | `FrostyPlugin/Projects/Binary/SingleFileProjectStorage.cs` |
| Added | `FrostyPlugin/Projects/Folder/FolderProjectStorage.cs` |
| Added | `FrostyPlugin/Projects/Folder/FolderSaveTransaction.cs` |
| Added | `FrostyPlugin/Projects/Folder/ProjectMetadata.cs` |
| Added | `FrostyPlugin/Projects/Folder/ProjectPathMap.cs` |
| Added | `FrostyPlugin/Projects/LegacyProjectReader.cs` |
| Added | `FrostyPlugin/Projects/ProjectCatalog.cs` |
| Added | `FrostyPlugin/Projects/ProjectMergePlanner.cs` |
| Added | `FrostyPlugin/Projects/ProjectPlugins.cs` |
| Added | `FrostyPlugin/Projects/ProjectSections.cs` |
| Added | `FrostyPlugin/Projects/ProjectState.cs` |
| Added | `FrostyPlugin/Projects/Yaml/ProjectEbxYaml.Reader.cs` |
| Added | `FrostyPlugin/Projects/Yaml/ProjectEbxYaml.Writer.cs` |
| Added | `FrostyPlugin/Projects/Yaml/ProjectEbxYaml.cs` |
| Modified | `FrostyPlugin/Windows/FrostyTaskWindow.xaml.cs` |

### FrostySdk

| Change | Repository path |
|---|---|
| Added | `FrostySdk/IO/EbxGraphAccess.cs` |
| Modified | `FrostySdk/IO/EbxReader.cs` |
| Modified | `FrostySdk/IO/EbxWriter.cs` |
| Modified | `FrostySdk/Managers/AssetManager.cs` |
| Modified | `FrostySdk/Managers/Entries/ChunkAssetEntry.cs` |

### Plugins

| Change | Repository path |
|---|---|
| Modified | `Plugins/BlueprintEditorPlugin/Editors/GraphEditor/LayoutManager/BaseLayoutManager.cs` |
| Modified | `Plugins/FrostyProjectMerger/ProjectMerger.cs` |
| Modified | `Plugins/TestPlugin/Handlers/InitFsCustomActionHandler.cs` |

### Tests

| Change | Repository path |
|---|---|
| Added | `Tests/OriginalProject/Adapters.cs` |
| Added | `Tests/OriginalProject/OriginalProject.csproj` |
| Added | `Tests/OriginalProject/Program.cs` |
| Added | `Tests/OriginalProject/compare.sh` |
| Added | `Tests/ProjectCompatibility/BinaryTests.cs` |
| Added | `Tests/ProjectCompatibility/FolderTests.cs` |
| Added | `Tests/ProjectCompatibility/GraphTests.cs` |
| Added | `Tests/ProjectCompatibility/IntegrationTests.cs` |
| Added | `Tests/ProjectCompatibility/LegacyTests.cs` |
| Added | `Tests/ProjectCompatibility/OriginalComparison.cs` |
| Added | `Tests/ProjectCompatibility/PluginTests.cs` |
| Added | `Tests/ProjectCompatibility/Program.cs` |
| Added | `Tests/ProjectCompatibility/ProjectCompatibility.csproj` |

### docs

| Change | Repository path |
|---|---|
| Added | `docs/folder-projects/00-Research-Summary.md` |
| Added | `docs/folder-projects/01-Repository-Architecture.md` |
| Added | `docs/folder-projects/02-Project-Lifecycle.md` |
| Added | `docs/folder-projects/03-FBProject-Format.md` |
| Added | `docs/folder-projects/04-EBX-Serialization.md` |
| Added | `docs/folder-projects/05-Asset-And-Plugin-Compatibility.md` |
| Added | `docs/folder-projects/06-Mod-Export-Pipeline.md` |
| Added | `docs/folder-projects/07-Dual-Format-Architecture.md` |
| Added | `docs/folder-projects/08-YAML-Specification.md` |
| Added | `docs/folder-projects/09-Editor-Integration.md` |
| Added | `docs/folder-projects/10-Conversion-And-Merging.md` |
| Added | `docs/folder-projects/11-Filesystem-And-Git.md` |
| Added | `docs/folder-projects/12-Performance-And-Scalability.md` |
| Added | `docs/folder-projects/13-Build-And-Test-Environment.md` |
| Added | `docs/folder-projects/14-Validation-Strategy.md` |
| Added | `docs/folder-projects/15-Implementation-Roadmap.md` |
| Added | `docs/folder-projects/16-Risks-And-Open-Questions.md` |
| Added | `docs/folder-projects/ARCHITECTURE.md` |
| Added | `docs/folder-projects/BINARY_COMPATIBILITY.md` |
| Added | `docs/folder-projects/COMPATIBILITY_MATRIX.md` |
| Added | `docs/folder-projects/IMPLEMENTATION_STATUS.md` |
| Added | `docs/folder-projects/KNOWN_ISSUES.md` |
| Added | `docs/folder-projects/PROJECT_FORMAT.md` |
| Added | `docs/folder-projects/TESTING.md` |
| Added | `docs/folder-projects/USER_GUIDE.md` |
| Added | `docs/folder-projects/WINDOWS_HANDOFF.md` |
| Added | `docs/folder-projects/WINDOWS_VALIDATION.md` |
| Added | `docs/folder-projects/YAML_SPECIFICATION.md` |
