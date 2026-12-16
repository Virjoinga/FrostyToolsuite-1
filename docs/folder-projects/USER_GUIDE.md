# Working with Frosty projects

Start Frosty Editor with the matching game profile and plugins. Use copies when trying a project from an older build. Keep a separate backup before importing another project, changing formats or testing a new plugin.

## Create and open

| Action | Menu item or shortcut |
|---|---|
| New single-file project | **New** (Ctrl+N) remains the default. |
| New folder project | **New Folder Project**. On first save, create or select an empty folder. Its name becomes the project name. |
| Open either format | **Open** (Ctrl+O) and select the `.fbproject` file or the folder's `project.yaml`. |
| Open by directory | **Open Project Folder** and select the directory containing `project.yaml`. |
| Return to a saved project | **Recent Projects** lists paths for the current game, with folder entries labeled. |
| See the path, format and profile or edit mod details | **Ctrl+Shift+P** for Project Properties. Save the project to persist those edits. |
| Return to an empty default project | **New** (Ctrl+N). If prompted, Yes saves edits, No discards them and Cancel keeps the project open. |

You can also drop **one** project file, manifest or project directory onto the editor. The first command-line argument accepts the same three forms. For example, run `FrostyEditor.exe "C:\Mods\Repairville"`. Existing Windows associations for `.fbproject` can continue to launch the editor. Keep general YAML files associated with your text editor.

The title bar shows **[Folder]** for a folder project. Use the same asset editors and standalone import and export tools in both formats.

## Save and convert

**Save** (Ctrl+S) keeps the active format. **Save As** (Ctrl+Shift+S) offers both formats, starting with the current one.

1. Choose **Single file** or **Folder**, then **Continue**.
2. For a separate copy, give the file a new name or create a new empty directory outside the source. Selecting an existing binary file can replace it after confirmation.
3. Press **Ctrl+Shift+P** to check the path before editing further. On success the editor continues in the new project. Canceling either dialog leaves the current project selected.

A project can contain changes that the original single-file specification cannot encode. Examples include a mod link, new superbundles or removed bundle membership. If a save reports a restriction, keep the source and save a folder copy. Remove unsupported edits only in a disposable copy when preparing a compatible binary. Opening a project never converts it.

## Collaborate or edit externally

Commit the entire folder project, including its manifest, settings, bundles, assets, sidecars and Git defaults. Keep `.frosty/` local. For large binaries, configure Git LFS before adding them, and fetch LFS content before opening a checkout. Use separate local working trees. Avoid editing or switching branches during a save.

When opening, reloading or importing a folder project, Frosty checks all managed YAML files. If several fail, one dialog shows the count. The editor log lists the full path and first error for each affected file. A single error also appears directly in the dialog. If the manifest is unreadable, Frosty can check YAML structure immediately. SDK-specific checks resume after the manifest is repaired. Syntax errors include the line and column reported by the parser. Check the preceding line too if a quote or bracket is missing. Use spaces for indentation. Write an empty string as `""` and an empty list as `[]`. After correcting the file, retry the operation. A failed reload leaves the active project in place.

For a text edit, start with a clean project. Edit the graph in `EBX/.../<name>.yaml`, keeping the identity, references, types and array order intact. Do not rename or edit the metadata sidecar just to change a field. Save in UTF-8 with LF endings. Use **Ctrl+Shift+R** to read the changes and check the asset. Both formats watch for outside changes and check file content before replacing a saved project. A change notification is a hint, so reload after external edits even when the title has no warning. Extra comments and custom formatting may disappear when the asset is rewritten. Binary payloads have integrity metadata. Use the corresponding Frosty importer to edit those assets.

When the editor and disk both have edits, avoid discarding either version.

1. Press **Ctrl+Shift+K** to save a recovery copy. Confirm the snapshot succeeded and record the path.
2. Press **Ctrl+Shift+R** to reload, selecting **No** to discard the in-memory edits only after securing the copy. If loading fails, inspect the reported file and correct it or restore a known good copy.
3. Compare the saved recovery copy with the reloaded project. Reapply or import the changes you want. Review conflicts before saving.

See [Project format](PROJECT_FORMAT.md) and [EBX YAML](YAML_SPECIFICATION.md) for file and field details.

## Import changes and export a mod

Open the destination, save a recovery copy, then use **File → Import from Project** with the Project Merger plugin installed. Select the incoming `.fbproject` or `project.yaml`. Choose **Yes** to prefer incoming conflicting payloads, **No** to keep current conflicts, or **Cancel** to abort. Independent assets and compatible bundle changes can still be imported with **No**. Incompatible identities, profiles, game versions and some plugin data can block the operation. A successful import closes open asset tabs. Check the changes and save the destination. The destination keeps its own project format and mod details.

Choose **File → Export to Mod** after making asset modifications. Fill in title, author, category and version, select your images if needed, and choose a `.fbmod` destination. Save the project separately to retain edited mod details. Use Frosty Mod Manager with the exported mod.

## Recover work

Configure autosaving under **Tools → Options → Autosave**. The defaults are five minutes and ten rotating slots. Autosave snapshots dirty projects, skips active operations and leaves edits unsaved in the project. Saving a recovery copy with **Ctrl+Shift+K** also works when autosave is disabled. Manual copies and emergency snapshots have separate timestamped names.

- **Ctrl+Shift+O** opens the recovery picker under `%LOCALAPPDATA%\Frosty\<profile>\Autosave`. Open the project-specific subdirectory, then the desired `.fbproject` or a snapshot's `project.yaml`. Use modification times to check which slot is recent. For folder snapshots, check the directory time. If an occupied folder slot cannot be written, Frosty keeps that copy and tries a fresh directory with a suffix. Older editor snapshots may be in `Autosave` beside the executable.
- **[Recovered]** in the title indicates a snapshot. Use **Save As** to choose a permanent destination outside the autosave tree. Normal Save prompts for a destination too. Verify the saved copy before cleaning up old snapshots.
- For a single-file backup such as `Example.fbproject.bak`, copy it elsewhere and give the copy a name ending in `.fbproject` before opening.
- After an interrupted folder save, copy the **entire** directory including `.frosty/` before attempting recovery. Reopen the working copy to let Frosty inspect its journal. If recovery reports unexpected files, keep the log and both versions. Avoid deleting the journal or overwriting the directory.
