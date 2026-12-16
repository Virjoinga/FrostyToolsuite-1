#Requires -Version 7.0
[CmdletBinding()]
param([switch] $BuildOnly)

$ErrorActionPreference = 'Stop'
if (-not $IsWindows) { throw 'Use Windows x64 with Visual Studio MSBuild.' }
$locator = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
if (-not (Test-Path -LiteralPath $locator)) { throw 'Install Visual Studio 2026 or newer with .NET desktop and C++ workloads.' }
$msbuild = & $locator -latest -products '*' -version '[18.0,)' -requires Microsoft.Component.MSBuild Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -find 'MSBuild\Current\Bin\amd64\MSBuild.exe' | Select-Object -First 1
if (-not $msbuild) { throw 'Missing VS 2026+ x64 MSBuild or C++ tools. Install the v145 toolset and Windows 10/11 SDK.' }
if (-not (Test-Path 'Registry::HKEY_CLASSES_ROOT\WScript.Shell')) { throw 'Mod Manager requires Windows Script Host COM registration.' }

Push-Location (Join-Path $PSScriptRoot '..')
try {
    if (-not (Test-Path 'Plugins/FrostyEmitterStackPlugin/Themes/Generic.xaml')) {
        throw 'Missing emitter sources. Run git submodule update --init --recursive.'
    }
    dotnet --version
    if ($LASTEXITCODE) { throw 'Install .NET 10 x64 SDK.' }
    Write-Host "Using $msbuild"
    & $msbuild FrostyEditor.slnx /restore /m:1 '/p:Configuration=Release - Final' /p:Platform=x64 /verbosity:minimal /clp:Summary
    if ($LASTEXITCODE) { throw 'Full solution build failed.' }
    if ($BuildOnly) { return }

    dotnet build Tests/ProjectCompatibility -c Release -m:1
    if ($LASTEXITCODE) { throw 'Compatibility runner build failed.' }
    foreach ($profile in 'bfn', 'pvz1', 'pvz2') {
        $options = @('--sweep')
        if ($profile -ne 'bfn') { $options += "--$profile" }
        dotnet Tests/ProjectCompatibility/bin/Release/net10.0-windows/ProjectCompatibility.dll @options
        if ($LASTEXITCODE) { throw "Failed $profile suite." }
    }
    & ./Tests/WindowsEditor/Run.ps1
    & ./Tests/OriginalProject/compare.ps1
}
finally {
    Pop-Location
}
