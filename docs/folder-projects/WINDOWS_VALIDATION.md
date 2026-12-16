# Windows editor acceptance checks

Use this as the release checklist. [Local Windows results](TESTING.md#native-windows-results) and the [compatibility matrix](COMPATIBILITY_MATRIX.md) distinguish executed tests from outstanding interactive checks. A successful cross-build or portable codec test does not exercise WPF, native codecs or an installed game. Record results by exact commit, Windows build, SDK and runtime, game profile and game head, plugin versions, case, result, elapsed time and log location. Keep all inputs and outputs private.

## Preparation

1. Follow [Testing](TESTING.md) to build the editor and plugins on x64 Windows. Prepare a separate unmodified editor from `eae6b79b73a115a5ac4eeed70add3fd7d5977d2e`. Use separate install trees and disposable user profiles to isolate shared AppData. Verify the correct build and game head before each run.
2. Confirm the feature build includes YamlDotNet 16.3.0 in the output or ThirdParty directory. Confirm Project Merger and the matching profile plugins appear in the loaded list. Generate or load the matching SDK through normal startup.
3. Use **copies** in a fresh short local NTFS path. Include a second root with spaces, periods and Unicode. Never open an original project for testing. Preserve the original hashes. Do not commit test projects, screenshots of proprietary content, logs containing private paths or game data.
4. Make one representative project per format with mod details, a built-in and custom category across the cases, icon and four distinct images. Include an EBX graph with internal and external references, a large array, TypeRef and nested structures. Include a texture or mesh with linked RES and CHUNK, bundle edits, a rename, a duplication, a localization edit and a legacy asset where supported. Include custom handlers actually installed on this profile. Save each and record expected identities, fields, metadata and payload hashes.
5. Make separate incoming and destination copies. Add one unique asset per copy and conflict on one value. Keep both copies and baseline logs unchanged throughout the matrix. Prepare incompatible profile and incompatible identity variants separately.

## Compare working directories

PowerShell 7 helper for comparing ordinary snapshots. Run in a console outside the working folders. It includes relative paths, SHA-256, length and UTC file timestamps, ignores only local transaction and Git directories and makes no edits.

```powershell
function Get-FrostyInventory([string]$Root) {
    $base = (Get-Item -LiteralPath $Root -ErrorAction Stop).FullName
    Get-ChildItem -LiteralPath $base -Force -File -Recurse -ErrorAction Stop |
        ForEach-Object {
            $name = [System.IO.Path]::GetRelativePath($base, $_.FullName).Replace('\', '/')
            if ($name -notmatch '^\.(frosty|git)/') {
                [pscustomobject]@{
                    Name = $name
                    Bytes = $_.Length
                    SHA256 = (Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256 -ErrorAction Stop).Hash
                    Ticks = $_.LastWriteTimeUtc.Ticks
                }
            }
        } | Sort-Object Name
}
$before = @(Get-FrostyInventory $workingFolder)
# Perform the case below, then run the next two lines.
$after = @(Get-FrostyInventory $workingFolder)
Compare-Object $before $after -Property Name,Bytes,SHA256,Ticks -CaseSensitive
```

For no-op saves, expect no rows. For a single scalar edit, expect two rows for one path, with different hashes. For conversions compare payload bytes by logical identity. File timestamps of newly created copies need not match. Preserve and inspect the journal separately in interruption cases.

## Matrix

B denotes single file, F denotes folder. Exercise each applicable case with both formats and record each direction separately.

| Case | Actions | Required outcome |
|---|---|---|
| Creation | File → New, Ctrl+N and toolbar New. Repeat with New Folder Project. Save, close, reopen and edit. | Quick New defaults to B. F asks for a directory on first Save. Normal Save preserves format. Close returns to empty B. |
| Open | Use Open and Ctrl+O to select B or the F manifest. Test both with recents. Test B, the F manifest and the F root by drop and command line with absolute and relative quoted paths. Double click associated B. Drop two files and a random YAML file. | Valid paths open the expected profile or clearly report mismatch. Plugin menus appear once. Non-project drops do not replace the session. Title, profile and path match Project Properties. |
| Recent history | Open the same F via root and manifest. Restart, move one project, try both responses to removal, clear the list, restart and switch profiles. | One canonical entry per project, clear persists, no deletion of project data, history separated by profile. |
| Cancellation | Dirty B and F, including unnamed and recovered projects. Try New, Open, Reload, Close, Exit and Alt+F4. Cancel each outer prompt. Repeat with Yes then cancel format choice or destination. Cancel overwrite. | Old tabs, edits, location, format and recents remain. No surprise save. No and a successful transition discard only the old unsaved state. |
| Failure handling | Select a truncated B, malformed graph, unresolved reference, unknown schema, missing sidecar or missing plugin. Attempt Save As with an inaccessible destination and inside the source. | Actionable error, no reported success. Original session remains editable. Reopen and verify original hashes. No partial project accepted. |
| Save As, A and B | B→B, B→F→B, F→F and F→B→F. Reopen after every step. Save again and check active path. Try a folder-only link through F→B. | Copies keep project data and preserve originals. An unsupported field blocks conversion and keeps source and active state. |
| D and E | Save a compatible B with the feature editor and open with unmodified editor. Repeat with a new F saved as B. Include authentic historical versions where available. | Unmodified editor opens each supported output, displays expected modifications, references and images and exports an equivalent mod. Record exact unsupported input versions separately. |
| F, import | For incoming→destination B→B, B→F, F→B and F→F, choose Yes, No and Cancel on independent copies. Repeat with duplicate IDs, conflicting bundle definitions, different games, head mismatch and custom handlers. | Yes prefers incoming conflicting payload. No preserves current payload. Independent changes import. Destination metadata and format remain. Cancel or rejection preserves the live catalog. Reopen after save and inspect all links and memberships. |
| G, incremental | Inventory F. Save twice, edit one scalar, then independently revert, rename, add and delete modifications. Use Git status and the inventory after each operation. | Clean saves leave content and timestamps unchanged. A scalar edit affects its graph only. Removed tracked asset files disappear. Unrelated files survive. No machine-specific paths are tracked. |
| External changes | Change one YAML value, preserving byte count and timestamp. Try Save, Save As and export. Use Save Recovery Copy then Reload. Repeat with checkout while idle and with a second editor writing one asset. | No silent overwrite. The warning is advisory. Disk fingerprint checks remain effective without watcher events. Snapshot preserves local edits independently. Reload shows disk state. |
| Autosave | Set one minute and two slots. Make unsaved edits across three intervals, including first save of unnamed projects. Close and reopen. Disable autosave. Try a manual recovery copy. | Two rotating slots per location and format, no mutation of active path or dirty flags. No concurrent saves during another task. Manual copy works with timer disabled. |
| Recovery | Open snapshots via Recover Autosave, Open and CLI. Try direct Save, cancel, retry with a new permanent destination. Open a copied binary backup renamed to end in .fbproject. | Recovered snapshots show the recovery indicator and require a permanent target. Source snapshot preserved. Restored backup matches preceding binary save. |
| Task windows | During a long save, load or import, press Alt+F4 on progress window. Exercise Cancel on game launch in an isolated supported installation. | Project operation stays modal until its callback finishes. No duplicate tasks or early success. Launch cancellation returns control. |
| Crash and disk faults | On separate disposable copies in an isolated VM, interrupt a multi-file commit after staging and during publish. Reopen. Try a locked binary and a full small test volume. | Prior complete state recovers, or completed state opens. If a conflicting third-party edit prevents recovery, expect an explicit error retaining recovery data. Preserve backups. |
| Editors | Exercise MeshSet, texture, localization, legacy, Blueprint layout and each installed custom handler. Export/import XML on a supported asset in both formats. | Reopen and verify substantive edits and dependencies. Compare XML to baseline for the same object. Check blueprint layouts after switching between B and F. |
| C, mod export | Export each equivalent pair with identical details and game head. Read both files with the same version of FrostyModReader. Import into untouched Mod Manager and deploy on a supported disposable installation. | Apply comparison rules below. No intermediate B appears. Both mods install, expose the same changes and produce equivalent game behavior. |
| H, real project | If authorized copies exist, repeat A–G on Repairville for Battle for Neighborville. Record cold and warm load, full and one-edit save, no-op save, export, bytes changed, peak working set and errors. | No lost assets or handler records. Compare to the unmodified build on the same machine. Report measured values and any supported-data failures, without extrapolating from synthetic tests. |

## Export comparison and automation gaps

Compare byte length and SHA-256 first. For differing outputs, use [FrostyModReader](../../FrostyPlugin/IO/FrostyModReader.cs) to compare header profile and game version, all `ReadModDetails()` fields, and resource type, name, flags, metadata, handler, bundles, hashes and `GetResourceData` bytes per `ReadResources()` record. Compare ordered lists where indices or action order matter. Physical payload offsets can differ only when the referenced data is identical. Check shared payload indices resolve to identical bytes. Explain every additional difference before accepting equivalence.

Remaining automation priorities are native file-dialog and nested cancellation coverage, WPF dispatcher races and focus changes, plugin loader and real SDK binding, original-editor interoperability, native compressor and deployment equivalence, NTFS lock and crash behavior, and realistic memory pressure. Keep these outside unattended cloud tests unless a licensed, isolated fixture and the necessary Windows environment are available.
