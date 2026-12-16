# Implementation status and ownership

Feature branch based on 1.0.7 eae6b79 and research ad7c715. The numbered research documents describe the original baseline and proposal.

| Owner | Exclusive scope |
|---|---|
| Orchestrator | ProjectState contracts, FrostyProject facade, catalog adapter, merge planning, integration, project files, CI, end-to-end tests and documentation |
| Worker 1 | SingleFileProjectStorage, binary tests, historical codec compatibility |
| Worker 2 | Project EBX YAML codec, SDK graph access, graph tests and YAML specification |
| Worker 3 | FolderProjectStorage, path policy, transactions, metadata, storage tests and format guide |
| Worker 4 | WPF editor, merge command, integration UI and user guide |

## Current handoff

The implementation is on `feature/folder-based-projects` in [Virjoinga/FrostyToolsuite-1](https://github.com/Virjoinga/FrostyToolsuite-1). The base is `1.0.7` at `eae6b79b73a115a5ac4eeed70add3fd7d5977d2e`. The feature branch includes the research commit `ad7c715`. No release or upstream merge has been made. The four workers returned ownership to the orchestrator after implementation. Worker 1 also covered the historical DB reader and targeted SDK fixes, worker 2 verified internal ID correspondence during conversion, and worker 4 covered real plugin handlers.

- Implemented independent binary and folder persistence, shared catalog transactions, manifest and graph schemas, format selection, recovery, conversion, merging and the existing mod pipeline. Default New and Ctrl+N still select a single file.
- Linux cross-compilation and synthetic execution are covered in [Testing](TESTING.md). The [matrix](COMPATIBILITY_MATRIX.md) records tested combinations. See [binary comparison evidence](BINARY_COMPATIBILITY.md) for independent results against the original codecs.
- **Release validation remains open.** Run [Windows acceptance](WINDOWS_VALIDATION.md) with original and updated builds, installed profile descriptors, native dependencies and representative project copies. Check [known issues](KNOWN_ISSUES.md) before approving distribution. No Repairville fixture was available.

## Navigation

[User guide](USER_GUIDE.md) · [Architecture](ARCHITECTURE.md) · [Folder layout](PROJECT_FORMAT.md) · [EBX schema](YAML_SPECIFICATION.md) · [Historical research](00-Research-Summary.md)
