#!/usr/bin/env bash
# Run after the Release build of ProjectCompatibility. No project files are supplied by the user.
set -euo pipefail
root=$(git rev-parse --show-toplevel)
cd "$root"
scratch=$(mktemp -d)
echo "Synthetic comparison directory: $scratch"
baseline=eae6b79b73a115a5ac4eeed70add3fd7d5977d2e
git archive "$baseline" FrostyPlugin/FrostyProject.cs FrostyPlugin/Mod/ModSettings.cs FrostySdk FrostyHash | tar -xf - -C "$scratch"
cp -R Tests/OriginalProject "$scratch/host"
cd "$scratch"
dotnet build FrostySdk/FrostySdk.csproj -c 'Release - Final' -m:1 -p:Platform=x64 -p:EnableWindowsTargeting=true "-p:SolutionDir=$scratch/" "$@"
dotnet build host/OriginalProject.csproj -c Release -m:1 "-p:OriginalRoot=$scratch" "$@"
original=host/bin/Release/net10.0-windows/OriginalProject.dll
for v in 16 17; do
    dotnet "$original" "$v" save
done
for route in direct through-folder new-folder; do
    dotnet "$root/Tests/ProjectCompatibility/bin/Release/net10.0-windows/ProjectCompatibility.dll" --baseline "$scratch" "$route"
    for v in 16 17; do
        dotnet "$original" "$v" read
    done
done
