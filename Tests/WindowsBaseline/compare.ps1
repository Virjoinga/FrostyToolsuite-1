[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$OriginalEditor,
    [Parameter(Mandatory)][string]$FeatureEditor,
    [Parameter(Mandatory)][string]$Game,
    [Parameter(Mandatory)][string]$Sample,
    [Parameter(Mandatory)][string]$ConfiguredEditor,
    [ValidateSet('GW2', 'BFN')][string]$Profile = 'GW2',
    [switch]$KeepArtifacts
)

$ErrorActionPreference = 'Stop'
$original = (Resolve-Path -LiteralPath $OriginalEditor).Path
$feature = (Resolve-Path -LiteralPath $FeatureEditor).Path
$gamePath = (Resolve-Path -LiteralPath $Game).Path
$samplePath = (Resolve-Path -LiteralPath $Sample).Path
$configured = (Resolve-Path -LiteralPath $ConfiguredEditor).Path
$scratch = [System.IO.Directory]::CreateTempSubdirectory('Frosty-WindowsBaseline-').FullName
Write-Output "Isolated comparison directory: $scratch"

try {
    $workspace = Join-Path $scratch 'workspace'
    New-Item -ItemType Directory -Path $workspace | Out-Null
    $inputProject = Join-Path $workspace 'input.fbproject'
    Copy-Item -LiteralPath $samplePath -Destination $inputProject
    $sampleHash = (Get-FileHash -LiteralPath $inputProject).Hash
    $cacheDirectory = Join-Path $workspace 'Caches'
    New-Item -ItemType Directory -Path $cacheDirectory | Out-Null
    $profileFiles = if ($Profile -eq 'BFN') {
        @{ Name = 'PVZBattleforNeighborville'; Cache = 'pvz3'; Key = 'PVZ3.key' }
    } else {
        @{ Name = 'GW2.Main_Win64_Retail'; Cache = 'pvz2'; Key = '' }
    }
    foreach ($cache in ($profileFiles.Cache + '.cache'), ($profileFiles.Cache + '_sbdata.cas')) {
        $source = Join-Path $configured "Caches/$cache"
        if (Test-Path -LiteralPath $source -PathType Leaf) {
            Copy-Item -LiteralPath $source -Destination $cacheDirectory
        }
    }
    $sdkFile = $profileFiles.Cache.ToUpperInvariant() + 'SDK.dll'
    $sdk = Join-Path $PSScriptRoot "../../FrostySdk/Profiles/$sdkFile"
    if (-not (Test-Path -LiteralPath $sdk -PathType Leaf)) {
        throw "Missing bundled FrostySdk/Profiles/$sdkFile."
    }
    $profiles = Join-Path $workspace 'Profiles'
    New-Item -ItemType Directory -Path $profiles | Out-Null
    Copy-Item -LiteralPath $sdk -Destination $profiles
    $sdk = Join-Path $profiles $sdkFile

    foreach ($build in @(@{ Name = 'feature'; Editor = $feature }, @{ Name = 'original'; Editor = $original })) {
        $output = Join-Path $scratch $build.Name
        $editor = $build.Editor
        $isFeature = ($build.Name -eq 'feature').ToString().ToLowerInvariant()
        dotnet build (Join-Path $PSScriptRoot 'WindowsBaseline.csproj') -c Release -o $output "-p:EditorDirectory=$editor" "-p:FeatureBuild=$isFeature"
        if ($LASTEXITCODE -ne 0) { throw "Could not build the $($build.Name) runner." }
        foreach ($assembly in 'FrostyEditor.dll', 'FrostyCore.dll', 'FrostySdk.dll') {
            if ((Get-FileHash -LiteralPath (Join-Path $editor $assembly)).Hash -ne
                (Get-FileHash -LiteralPath (Join-Path $output $assembly)).Hash) {
                throw "The $($build.Name) runner references a different $assembly."
            }
        }
        $pluginDirectory = Join-Path $workspace 'Plugins'
        New-Item -ItemType Directory -Force -Path $pluginDirectory | Out-Null
        foreach ($plugin in 'FsLocalizationPlugin.dll', 'MeshSetPlugin.dll', 'TestPlugin.dll') {
            Copy-Item -LiteralPath (Join-Path $editor "Plugins/$plugin") -Destination $pluginDirectory -Force
        }
        $runArguments = @((Join-Path $output 'WindowsBaseline.dll'), $gamePath, $workspace, $sdk, $editor, $profileFiles.Name)
        if ($profileFiles.Key) {
            $runArguments += (Join-Path $configured $profileFiles.Key)
        }
        & dotnet @runArguments
        $exitCode = $LASTEXITCODE
        if ((Get-FileHash -LiteralPath $inputProject).Hash -ne $sampleHash -or
            (Get-FileHash -LiteralPath $samplePath).Hash -ne $sampleHash) {
            throw 'The supplied project or its working input copy changed.'
        }
        if ($exitCode -ne 0) { throw "The $($build.Name) comparison failed with exit code $exitCode." }
    }
}
finally {
    if (-not $KeepArtifacts) {
        $resolved = (Resolve-Path -LiteralPath $scratch).Path
        $temporaryDirectory = [System.IO.Path]::GetFullPath([System.IO.Path]::GetTempPath()).TrimEnd([System.IO.Path]::DirectorySeparatorChar)
        if ((Split-Path -Parent $resolved) -ne $temporaryDirectory -or
            (Split-Path -Leaf $resolved) -notlike 'Frosty-WindowsBaseline-*') {
            throw "Unexpected comparison directory '$resolved'. Cleanup canceled."
        }
        Remove-Item -LiteralPath $resolved -Recurse -Force
    }
}
