# Reproduce the implementation checks

Start in the root of Virjoinga/FrostyToolsuite-1 on `feature/folder-based-projects`. Use a disposable worktree for builds. Confirm the remote and base with `git remote -v`, `git rev-parse HEAD`, `git merge-base HEAD 1.0.7` and `git submodule status`. Fetch the pinned baseline commit if using a shallow checkout. For the complete solution run `git submodule update --init --recursive`. The affected managed targets below do not depend on the two submodules.

## Toolchain and restoration

The active editor targets net10.0-windows. Install a current x64 .NET 10 SDK. The executed environment used 10.0.405 and MSBuild from that SDK. Check `dotnet --info`, `dotnet --list-sdks`, `dotnet nuget list source` and `dotnet nuget locals global-packages --list`. On Linux the test runner resolves the SDK's LZ4 imports to the system liblz4.so.1 (Debian package liblz4-1). On Windows it copies the fork's existing native LZ4 DLL. Use a fresh process for each profile because the generated assemblies share a CLR identity.

For a temporary Linux installation see the [original bootstrap commands](13-Build-And-Test-Environment.md). NuGet restore runs as part of each build. The feature adds YamlDotNet 16.3.0 to FrostyCore and the test runner. The runner explicitly references the compiled DLLs to avoid loading the WPF dependency graph. It does not modify desktop runtime requirements. Confirm YamlDotNet.dll is present in the editor output or ThirdParty directory.

If network access is restricted, provision an approved local NuGet feed with the exact packages including transitive dependencies and matching WindowsDesktop reference pack. Preserve the SDK version. On an online host, restore the same targets with a new NUGET_PACKAGES directory and copy the resulting .nupkg files to that feed. Use `--source /absolute/path/to/feed` on each build. The offline comparison runs here used `-p:NuGetAudit=false` with a prepopulated feed. Run online auditing separately before release, including the pre-existing MessagePack advisory identified in chapter 13. No audit setting is changed in the projects or CI.

## Linux or Windows with Bash

Use Bash on Linux or the [PowerShell equivalent in CI](../../.github/workflows/project-compatibility.yml) on Windows. Keep the final slash on SolutionDir. Do not use the default Debug configuration for production DLLs.

```bash
set -euo pipefail
for p in FrostyEditor/FrostyEditor \
    Plugins/FrostyProjectMerger/ProjectMerger \
    Plugins/BlueprintEditorPlugin/BlueprintEditorPlugin \
    Plugins/MeshSetPlugin/MeshSetPlugin \
    Plugins/TestPlugin/TestPlugin \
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

The Linux build of FrostyEditor.slnx failed at MSB3202. The project and its other files are split between directories differing only in capitalization (PVZBundleManagerPlugin and PvZBundleManagerPlugin). In a disposable copy, fixing just the solution reference left a missing Manage.png. Combining both directory trees and adjusting the path in that copy reproduced three baseline failures. Mod Manager requires ResolveComReference (MSB4803), FrostyShaders requires the Visual C++ target files (MSB4278), and the separate emitter plugin could not resolve FrostyDockablePanel in XAML (MC3074). The repository solution and submodules were left unchanged.

For the full build use a case-insensitive Windows checkout with Visual Studio capable of .NET 10 and .slnx, desktop .NET and C++ workloads, Windows SDK, .NET Framework 4.8 targeting pack for older components and registered Windows Script Host COM support. In x64 Developer PowerShell run `MSBuild.exe FrostyEditor.slnx /restore /m:1 "/p:Configuration=Release - Final" /p:Platform=x64`. Record exact VS and toolset versions. Follow [Windows acceptance](WINDOWS_VALIDATION.md) including D, E and H before release. The hosted workflow is configured for managed validation on pull requests or manual dispatch. No hosted run or full Windows build was executed here.
