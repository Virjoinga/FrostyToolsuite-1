# Original Windows editor compatibility

Build the feature and the unmodified `eae6b79b73a115a5ac4eeed70add3fd7d5977d2e` editor in separate directories using Release - Final x64. Build FsLocalizationPlugin, MeshSetPlugin and TestPlugin against each build. Provide the game installation, a compatible existing project and the configured editor directory for matching caches and the BFN key. Run this check from PowerShell 7 on Windows with the .NET 10 Desktop runtime.

```powershell
./Tests/WindowsBaseline/compare.ps1 `
    -OriginalEditor $baselineOutput -FeatureEditor $featureOutput `
    -Profile BFN -Game $gamePath -Sample $projectPath -ConfiguredEditor $configuredOutput
```

Use `-Profile GW2` for Garden Warfare 2. The runner uses a fresh copy of the sample and isolates the config, caches, generated projects and mods. It checks the sample hash after both processes and removes the temporary directory on success or failure. Use `-KeepArtifacts` only when retaining the copies for diagnosis. The BFN key is read into process memory from the configured editor path.

The two processes reference and verify the exact editor, core and SDK DLLs supplied to the script. They initialize the installed game catalog and selected production plugins, then exercise the original and feature WPF project load code with an invisible owner. The test does not drive menus or launch the game. It compares the sample's modified graph identities and counts, both binary exports, and the folder-first SkeletonAsset edit and export. If the original reader loses the graph, the harness tests an original-writer control and returns a failure.
