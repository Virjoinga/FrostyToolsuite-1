# Run after the Release build of ProjectCompatibility.
[CmdletBinding()]
param(
    [string[]]$BuildArguments = @()
)

$ErrorActionPreference = 'Stop'

function Invoke-FrostyComparisonCommand {
    param(
        [string]$Command,
        [string[]]$Arguments
    )

    & $Command @Arguments
    if ($LASTEXITCODE -ne 0) {
        throw "$Command failed with exit code ${LASTEXITCODE} ($($Arguments -join ' '))."
    }
}

$root = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '../..')).Path
$runner = Join-Path $root 'Tests/ProjectCompatibility/bin/Release/net10.0-windows/ProjectCompatibility.dll'
if (-not (Test-Path -LiteralPath $runner -PathType Leaf)) {
    throw 'Build Tests/ProjectCompatibility/ProjectCompatibility.csproj in Release first.'
}

$baseline = 'eae6b79b73a115a5ac4eeed70add3fd7d5977d2e'
$scratch = Join-Path ([System.IO.Path]::GetTempPath()) "Frosty-OriginalProject-$([Guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory -Path $scratch | Out-Null
Write-Output "Synthetic comparison directory: $scratch"

# Use a file to preserve the archive bytes in Windows PowerShell pipelines.
$archive = Join-Path $scratch 'baseline.tar'
Invoke-FrostyComparisonCommand 'git' @(
    '-C', $root, 'archive', '--format=tar', "--output=$archive", $baseline,
    'FrostyPlugin/FrostyProject.cs', 'FrostyPlugin/Mod/ModSettings.cs', 'FrostySdk', 'FrostyHash'
)
Invoke-FrostyComparisonCommand 'tar.exe' @('-xf', $archive, '-C', $scratch)
Remove-Item -LiteralPath $archive

$comparisonHost = Join-Path $scratch 'host'
New-Item -ItemType Directory -Path $comparisonHost | Out-Null
foreach ($file in 'OriginalProject.csproj', 'Program.cs', 'Adapters.cs') {
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot $file) -Destination $comparisonHost
}

Push-Location -LiteralPath $scratch
try {
    Invoke-FrostyComparisonCommand 'dotnet' (@(
        'build', 'FrostySdk/FrostySdk.csproj', '-c', 'Release - Final', '-m:1',
        '-p:Platform=x64', '-p:EnableWindowsTargeting=true', "-p:SolutionDir=$scratch/"
    ) + $BuildArguments)
    Invoke-FrostyComparisonCommand 'dotnet' (@(
        'build', 'host/OriginalProject.csproj', '-c', 'Release', '-m:1', "-p:OriginalRoot=$scratch"
    ) + $BuildArguments)

    $original = Join-Path $comparisonHost 'bin/Release/net10.0-windows/OriginalProject.dll'
    foreach ($version in '16', '17') {
        Invoke-FrostyComparisonCommand 'dotnet' @($original, $version, 'save')
    }
    foreach ($route in 'direct', 'through-folder', 'new-folder') {
        Invoke-FrostyComparisonCommand 'dotnet' @($runner, '--baseline', $scratch, $route)
        foreach ($version in '16', '17') {
            Invoke-FrostyComparisonCommand 'dotnet' @($original, $version, 'read')
        }
    }
}
finally {
    Pop-Location
}
