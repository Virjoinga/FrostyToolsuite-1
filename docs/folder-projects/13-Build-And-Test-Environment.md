# Build And Test Environment

[Research index](00-Research-Summary.md) · 1.0.7 @ eae6b79b73

## Reproduce the investigated checkout

```bash
git ls-remote https://github.com/Virjoinga/FrostyToolsuite-1 refs/heads/1.0.7
git clone --single-branch --branch 1.0.7 https://github.com/Virjoinga/FrostyToolsuite-1
cd FrostyToolsuite-1
git remote -v
git status -sb
git rev-parse HEAD
git rev-parse origin/1.0.7
```

For baseline tests pin `eae6b79b73a115a5ac4eeed70add3fd7d5977d2e` even if remote advances. Use a disposable archive for builds. Keep generated output, probes and package downloads outside the research tree.

## Executed in Cloud

Debian 13 x64, no preinstalled dotnet, Mono or full MSBuild found. Initial sandbox proxy failed. Authorized network access allowed GitHub, Microsoft and NuGet downloads. Official dotnet-install installed 8.0.428 during discovery and 10.0.405 after verifying actual targets. Only 10 is needed. Use a writable existing HOME and DOTNET_CLI_HOME. Commands below reproduce the successful configuration from repository root with fresh paths.

```bash
work=$(mktemp -d)
mkdir -p "$work/base" "$work/home"
git archive eae6b79b73a115a5ac4eeed70add3fd7d5977d2e | tar -x -C "$work/base"
curl -fsSL https://dot.net/v1/dotnet-install.sh -o "$work/install.sh"
bash "$work/install.sh" --version 10.0.405 --install-dir "$work/sdk" --no-path
export HOME="$work/home" DOTNET_CLI_HOME="$work/home" PATH="$work/sdk:$PATH"
cd "$work/base"
dotnet --info
dotnet build FrostyEditor/FrostyEditor.csproj -c 'Release - Final' -p:Platform=x64 -p:EnableWindowsTargeting=true -p:SolutionDir="$PWD/" -m:1
```

Substitute the paths below for additional builds. Preserve SolutionDir with trailing separator for custom copy targets. The initial plain build without these overrides returned Build FAILED with zero printed errors. Do not infer a particular cause from that result.

| Target | Observed result |
|---|---|
| FrostyEditor/FrostyEditor.csproj | Success, 106 warnings and zero errors, 36.93 s reported including restore. Hash, SDK, Controls, Core, ModSupport compiled. Linux host launcher by default. |
| Plugins/FrostyProjectMerger/ProjectMerger.csproj | Success, 16 warnings. |
| Plugins/TestPlugin/TestPlugin.csproj | Success, 24 warnings. |
| FrostyModManager/FrostyModManager.csproj | MSB4803 ResolveComReference unsupported in dotnet MSBuild. IWshRuntimeLibrary [FrostyModManager/FrostyModManager.csproj L128–136](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostyModManager/FrostyModManager.csproj#L128-L136). |
| FrostyEditor.slnx | MSB3202 in the initial archive for absent Plugins/FrostyEmitterStackPlugin/ScalableEmitterEditorPlugin.csproj and case mismatch PVZBundleManagerPlugin vs tracked PvZBundleManagerPlugin. [FrostyEditor.slnx L70](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostyEditor.slnx#L70) [FrostyEditor.slnx L110](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostyEditor.slnx#L110) |

Warnings include missing MinimumRecommendedRules.ruleset, read-count diagnostics and NuGet NU1902 for MessagePack 3.1.8 ([advisory](https://github.com/advisories/GHSA-qhrr-8q5h-9q3h)). No packages were changed. Check package copy targets and runtime contents, particularly ThirdParty dependencies excluded from automatic runtime assets [FrostyEditor/FrostyEditor.csproj L68–82](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostyEditor/FrostyEditor.csproj#L68-L82) [FrostyPlugin/FrostyCore.csproj L72–111](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostyPlugin/FrostyCore.csproj#L72-L111) [FrostySdk/FrostySdk.csproj L72–100](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostySdk/FrostySdk.csproj#L72-L100). Successful compilation does not demonstrate WPF or plugin execution.

### Executed isolated probes

In a temporary `dotnet new console` net10.0 project, reference the built FrostySdk.dll by HintPath under FrostySdk/bin/Release/Final, keep FrostyHash.dll beside it and add HashifyNET 7.1.1 to the **probe only**. Use `dotnet run -c Release`. Platform annotations can warn. Do not reference WindowsDesktop in the portable probe.

| Procedure | Observation |
|---|---|
| NativeWriter(memoryStream,true).WriteNullTerminatedString("café"), rewind, NativeReader.ReadNullTerminatedString | `636166C3A900` then `cafÃ©`. |
| ReadBytes(4) on one byte 0x61. Separately ReadByte twice on same one-byte input | `61000000` and 97 twice. Missing terminator could keep returning a stale byte. Bound all sections. [FrostySdk/IO/NativeReader.cs L445–485](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostySdk/IO/NativeReader.cs#L445-L485) |
| Dispose DbReader over MemoryStream and inspect CanRead | False. InitFS using DbReader on shared BaseStream risks closing it before subsequent stubs. [FrostySdk/IO/NativeReader.cs L487–499](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostySdk/IO/NativeReader.cs#L487-L499) [Plugins/TestPlugin/Handlers/InitFsCustomActionHandler.cs L61–87](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/Plugins/TestPlugin/Handlers/InitFsCustomActionHandler.cs#L61-L87) |
| ProfilesLibrary.Initialize(Array.Empty<Profile>()), inspect private static m_profiles for diagnostic enumeration | 27 profiles in embedded resource. PVZBattleforNeighborville version 5, FIFA18 version 4, DragonAgeInquisition version 2, Dead Space version 6. [FrostySdk/ProfilesLibrary.cs L132–218](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostySdk/ProfilesLibrary.cs#L132-L218) |
| Select DragonAgeInquisition via Initialize(string), call EbxReader.CreateProjectReader(new MemoryStream(new byte[64]),null) and ReadAsset<EbxAsset>() | Reader position after construction 0, resulting IsValid false. Synthetic buffer only. Constructor control flow [FrostySdk/IO/EbxReader.cs L595–598](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostySdk/IO/EbxReader.cs#L595-L598) [FrostySdk/IO/EbxReader.cs L658–676](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostySdk/IO/EbxReader.cs#L658-L676). |

Download [YamlDotNet archive](https://api.nuget.org/v3-flatcontainer/yamldotnet/16.3.0/yamldotnet.16.3.0.nupkg) and inspect `unzip -l`. SHA-256 `e068bcc1243c46c8bfdfe2f27a026bfff03cde7c67d9f37c2cdd70bd24a9dfd4`. Reference lib/net8.0/YamlDotNet.dll in the probe. Iterate `new YamlDotNet.Core.Parser(new StringReader(text))` using MoveNext and inspect Current. Duplicate `key` entries with plain on and quoted 001 yielded distinct scalar events, anchors and aliases surfaced as events, incomplete flow list threw YamlException. Application-level validation required. Chapter 12 records synthetic timings. [SharpYaml 2.1.1](https://api.nuget.org/v3-flatcontainer/sharpyaml/2.1.1/sharpyaml.2.1.1.nupkg) archive contained lib/netstandard2.0/SharpYaml.dll. No SharpYaml runtime test.

## Windows procedure proposed, unexecuted

Use a fresh pinned worktree, Windows x64 with Visual Studio 2026 or compatible full MSBuild, .NET 10 SDK and Windows Desktop runtime, managed desktop workload, COM Windows Script Host, C++ v145 and Windows 10 SDK for shader project [Shaders/FrostyShaders.vcxproj L22–51](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/Shaders/FrostyShaders.vcxproj#L22-L51). Install .NET Framework 4.8 targeting pack for historical projects only if needed. README VS2022 guidance predates this target mix. Verify toolchains with `dotnet --list-sdks`, `msbuild -version` and VS Installer. Restore from NuGet. From x64 Developer PowerShell at repo root run each project separately.

```powershell
$root = (Get-Location).Path + "\"
msbuild FrostyEditor/FrostyEditor.csproj -restore -m -p:Platform=x64 "-p:Configuration=Release - Final" "-p:SolutionDir=$root"
msbuild FrostyModManager/FrostyModManager.csproj -restore -m -p:Platform=x64 "-p:Configuration=Release - Final" "-p:SolutionDir=$root"
```

Repeat for profile plugins including chapter 5 handlers, verify copies under the executable directory, launch with correct working directory and check logs for plugin discovery. Test complete solution only after initializing pinned submodules and resolving case collisions. Windows case-insensitive checkout may conflate two differently cased directories. Do not silently omit projects. Existing workflow [.github/workflows/build.yml L22–58](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/.github/workflows/build.yml#L22-L58) targets missing FrostyEditor/FrostyEditor.sln. A future Windows runner should verify installed workloads and build explicit project paths in separate jobs, use synthetic fixtures only and keep game-dependent validation local. No workflow created or triggered.

No installed game or supplied .fbproject fixture was used. Test binary records, simple SDK primitives and proposed detached records without games. Full generated types, descriptors, compression libraries, real asset resolution and WPF require validation with matching licensed installation and profile. Do not distribute private fixtures.

## Follow-up build checks

**Executed**. Adding `-r win-x64 --no-self-contained` to the editor build produced a PE32+ x86-64 Windows GUI FrostyEditor.exe, 15 warnings and no errors on the warm build. No Windows launch was attempted.

**Submodule correction**. A plain git archive omits the gitlink contents. Run `git submodule update --init --recursive` and `git submodule status` in the pinned checkout. For a disposable archive additionally run the following from the checkout with the same work variable.

```bash
for d in Plugins/FrostyEmitterStackPlugin Plugins/FrostyShaderDataPlugin
do
  mkdir -p "$work/base/$d"
  git -C "$d" archive HEAD | tar -x -C "$work/base/$d"
done
```

The solution retry then failed only at the PVZ/PvZ project path during restore. An additional diagnostic in the disposable copy linked the actual project file into the differently cased directory. This did not change tracked files. With that alias the solution reached compilation and reported 279 warnings and three errors. MSB4803 for manager COM, MSB4278 missing Visual C++ Microsoft.Cpp.Default.props and MC3074 unresolved FrostyDockablePanel in emitter Generic.xaml line 27. This alias does not reproduce a fully case-insensitive checkout. Recheck the emitter's net48 references and controls on Windows before attributing a platform-independent failure. Do not apply that alias as a repository fix.

## Executed synthetic SDK experiment

> Correction from implementation testing. The original PVZ1-labelled probe used the PVZ1 profile with a PVZ3 assembly. The raw sizes below describe that experiment only. Use the isolated processes in [Testing](TESTING.md), which print the actual SDK path. The real PVZ1 SDK reproduced the reader issue and exposed a separate final-array alignment problem. Both now have regression coverage in [Binary compatibility](BINARY_COMPATIBILITY.md).

The fork already tracks PVZ1SDK, PVZ2SDK and PVZ3SDK under FrostySdk/Profiles. The following diagnostic steps use these locally with synthetic values only. Run a fresh console process per profile because the modules share assembly identity.

1. Initialize ProfilesLibrary as above and select `PVZ.Main_Win64_Retail` or `PVZBattleforNeighborville`. Resolve ProfilesLibrary.SDKFilename (PVZ1SDK and PVZ3SDK respectively). Load that DLL using Assembly.LoadFrom and obtain type `FrostySdk.Ebx.SkeletonAsset`. System.Reflection.Metadata also confirmed Hierarchy and BoneNames on PVZ3SDK. Instantiate it, construct `new EbxAsset(instance)`, add CString("root") through BoneNames. One object, one root and one exported instance were observed. `EbxXmlWriter(asset, stream, null, 2, false).WriteObjects()` produced 793 bytes including root text for both profiles without game files.
2. Call `EbxBaseWriter.CreateProjectWriter(new MemoryStream(), EbxWriteFlags.IncludeTransient).WriteAsset(asset)` retaining the writer to inspect ToByteArray. On BFN the factory selected EbxWriterV2. With no game descriptor setup, GetClass dereferenced patchStd and threw NullReferenceException at [FrostySdk/IO/EbxWriter.cs L2185–2206](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostySdk/IO/EbxWriter.cs#L2185-L2206). This does not predict the result on a correctly initialized game.
3. PVZ1 EbxWriter produced 1,248 bytes beginning CE D1 B2 0F. Repeat with Hierarchy populated with all integers 0 through 99,999 in order. Output 401,280 bytes, XML 4,789,691 bytes. Both project payload tests showed `EbxReader.CreateProjectReader(stream,null)` Position 0 and `ReadAsset<EbxAsset>().IsValid` false. This confirms the passthrough issue on writer-produced inner payloads, not just malformed input. No whole .fbproject load was exercised.
4. Control on the large sample using `EbxReader.CreateReader` on a fresh stream recognized the saved file GUID. Make Profiles/PVZ1SDK.dll available relative to the console working directory, resolve the EbxClasses assembly name to this already loaded SDK as the app does, then `TypeLibrary.Initialize(true)` before ReadAsset. The ordinary reader returned a valid asset and SequenceEqual over all 100,000 Hierarchy values was true. Without the SDK, Initialize(false) and dynamic type reconstruction failed on SetInstanceGuid in this probe. See [FrostySdk/TypeLibrary.cs L683–708](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostySdk/TypeLibrary.cs#L683-L708) [FrostySdk/IO/EbxReader.cs L848–884](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostySdk/IO/EbxReader.cs#L848-L884) [FrostyEditor/App.xaml.cs L108–130](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostyEditor/App.xaml.cs#L108-L130).

These experiments establish a practical Linux regression harness for some SDK and graph behavior. They do not establish project UI parity or BFN project load, save or export.
