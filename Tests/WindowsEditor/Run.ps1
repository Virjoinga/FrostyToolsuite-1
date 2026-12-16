param(
    [string]$EditorOutput = (Join-Path $PSScriptRoot '../../FrostyEditor/bin/Release/Final'),
    [string]$BfnGame,
    [string]$BfnSdk
)

$ErrorActionPreference = 'Stop'
$editor = (Resolve-Path -LiteralPath $EditorOutput).ProviderPath
if (-not (Test-Path -LiteralPath (Join-Path $editor 'FrostyEditor.dll') -PathType Leaf)) {
    throw 'Build FrostyEditor for Release - Final before running the WPF smoke test.'
}

$sandbox = [System.IO.Directory]::CreateTempSubdirectory('FrostyWindowsEditor-').FullName
$run = Join-Path $sandbox 'run'
$intermediate = Join-Path $sandbox 'obj/'
try {
    New-Item -ItemType Directory -Path $run | Out-Null
    Get-ChildItem -LiteralPath $editor | Where-Object { $_.Name -notin 'Profiles','TmpProfiles','Caches' -and $_.Extension -ne '.key' } |
        Copy-Item -Destination $run -Recurse
    New-Item -ItemType Directory -Path (Join-Path $run 'TmpProfiles') | Out-Null
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot '../../FrostySdk/Profiles/PVZ1SDK.dll') -Destination (Join-Path $run 'TmpProfiles')
    $buildArgs = @('build', (Join-Path $PSScriptRoot 'WindowsEditor.csproj'), '--configuration', 'Release',
        '--output', $run, "-p:EditorOutput=$editor", "-p:BaseIntermediateOutputPath=$intermediate")
    dotnet @buildArgs
    if ($LASTEXITCODE -ne 0) { throw 'Failed to build the Windows editor smoke test.' }
    if ($BfnGame) {
        $sdk = Join-Path $editor 'TmpProfiles/PVZ3SDK.dll'
        if (!(Test-Path -LiteralPath $sdk)) { $sdk = Join-Path $editor 'Profiles/PVZ3SDK.dll' }
        if ($BfnSdk) { $sdk = $BfnSdk }
        Copy-Item -LiteralPath $sdk -Destination (Join-Path $run 'TmpProfiles/PVZ3SDK.dll')
        dotnet (Join-Path $run 'WindowsEditor.dll') (Resolve-Path -LiteralPath $BfnGame).ProviderPath (Join-Path $editor 'PVZ3.key')
        if ($LASTEXITCODE -ne 0) { throw 'The BFN startup test failed.' }
        return
    }
    dotnet (Join-Path $run 'WindowsEditor.dll')
    if ($LASTEXITCODE -ne 0) { throw 'The Windows editor smoke test failed.' }
}
finally {
    $temp = [System.IO.Path]::TrimEndingDirectorySeparator([System.IO.Path]::GetFullPath([System.IO.Path]::GetTempPath()))
    $target = [System.IO.Path]::GetFullPath($sandbox)
    if ([System.IO.Path]::GetDirectoryName($target) -eq $temp -and
        [System.IO.Path]::GetFileName($target).StartsWith('FrostyWindowsEditor-')) {
        Remove-Item -LiteralPath $target -Recurse -Force
    }
}
