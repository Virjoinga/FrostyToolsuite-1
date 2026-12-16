# Validation boundaries and operational limits

## Before distributing

- WPF was cross-compiled on Linux. The application has not been run under Windows, with installed Frostbite games, or against a real Repairville project. Verify the actual menus, profile switching, window lifetime, remote project paths, restart recovery, native compression, shader and texture behavior, installed SDKs and plugin discovery. See [Windows checks](WINDOWS_VALIDATION.md).
- The complete solution still requires Visual Studio, Windows COM and C++ targets. The new CI workflow builds the affected managed projects and runs compatibility tests. No hosted Windows run has been observed.
- The bundled BFN SDK supports graph testing without game data. BFN project EBX and runtime writers also need game descriptor state. PVZ1 results cannot establish BFN binary or mod equivalence.
- Original-client evidence is limited to the fixtures in [binary comparison](BINARY_COMPATIBILITY.md). Historical projects from other plugins, native CAS codecs and the full standalone XML import UI need representative samples.

## Representability and trust

- The active Project Merger uses the shared implementation. The separate net48 ProjectUpdaterPlugin is outside FrostyEditor.slnx and still refers to an obsolete native project. Its historical binary-only utility was left untouched. Use the supported Import from Project command.

- The existing v16/v17 format cannot express newly defined superbundles, removed memberships, mod links, explicit plugin dependency lists, CHUNK links or arbitrary auxiliary fields. Folder-to-binary conversion rejects unsupported records. Legacy text decoding can misinterpret non-ASCII header or name strings, so strict conversion rejects those fields. Empty optional binary image or metadata buffers can be indistinguishable from absence. Category text survives binary storage, while the UI reconstructs its selector index. Binary writers can compact local object numbers and reorder instances. Keep the source for exact YAML layout and comments.
- The existing mod format does not carry new superbundle definitions or bundle removals. Export reports these cases. Runtime handlers may have game-specific restrictions. A project can contain editor-only transient edits excluded by the existing exporter.
- Opening the same project requires the same profile and matching plugins. Cross-version merges with differing nonzero game heads are refused. Conflicting unknown custom records cannot be generically split, merged or migrated. An unavailable handler, ambiguous identity, missing base asset or unsupported SDK field can prevent loading rather than silently omitting it. Use trusted plugins and projects. The YAML parser does not instantiate arbitrary CLR names, but existing binary parsers, SDKs and third-party callbacks are not sandboxes.
- The catalog rollback restores tracked project changes. A plugin can mutate private or external state outside that transaction. If rollback also fails, keep the original files, close the session without saving over them and reopen from a known good copy.
- Metadata is capped at 16 MiB per document. Graphs are capped at 256 MiB per document, eight million nodes and bounded nesting. Binary payloads are held as arrays. Large projects require sufficient memory and local disk space for snapshots and changed-file backups. Saving recomputes candidate YAML and verifies file hashes, even on a no-op. Incrementality is at the filesystem level.

## Collaboration and recovery

- Use a short local root and one working copy per contributor. Open requires access to the private transaction directory. Use explicit reload for outside edits. Do not check out, sync or merge the working tree during a save. Locks coordinate participating writers. Atomic file replacement and recovery journals cannot provide filesystem-wide atomic visibility or protect against every external race or power failure.
- Do not remove .frosty during recovery. The journal retains previous changed files, not a complete independent archive. A conflict during recovery requires inspecting the reported path before retrying. Binary conflict checks use length and last-write time. A deliberate edit restoring both can escape detection.
- Without a tracked central index, a complete asset pair absent on a fresh checkout is indistinguishable from an intentional deletion. Git history and backups are essential. A missing half of a pair is an error. Preserve payload metadata and checksums. Use the editor for topology changes that affect SDK reference counts, relationships or transient flags.
