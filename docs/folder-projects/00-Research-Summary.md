# Research Summary

> These numbered chapters describe the unmodified 1.0.7 baseline and the original proposal. For the feature branch, start with [Implementation status](IMPLEMENTATION_STATUS.md), [Architecture](ARCHITECTURE.md) and the [User guide](USER_GUIDE.md).

## Decision

Keep `.fbproject` as the default and a permanent peer. Add an independent folder provider behind the current `FrostyProject` API. Share the game catalog, editing session, validated change records, merge policy and existing mod writer. Store ordinary EBX graphs as typed YAML, binary changes verbatim and plugin changes in bounded envelopes. Open never converts. Save follows the current location. Save As is the explicit conversion operation.

**Baseline** [Virjoinga/FrostyToolsuite-1](https://github.com/Virjoinga/FrostyToolsuite-1/tree/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e), `1.0.7`, `eae6b79b73a115a5ac4eeed70add3fd7d5977d2e`. The empty workspace was populated with a single-branch clone after remote verification. Origin, HEAD and remote branch tip agreed before switching to `research/folder-based-projects`. All conclusions concern this checkout. No external upstream behavior was substituted. Historical comparisons use ancestors in this fork.

**Evidence key**. Chapters 1–6 describe source behavior. Execution results are explicitly identified in 13. Risks deduced from control flow require fixtures unless reproduced. Chapters 7–12 and 14–16 are proposals and acceptance criteria. No application changes, new dependencies, workflow changes or conversion were made.

## Findings that change the plan

- `FrostyProject.Load` mutates the global catalog. A second project object cannot isolate a merge. The plugin has its own inconsistent parser. Extract one staged decoder first. See [FrostyPlugin/FrostyProject.cs L598–635](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostyPlugin/FrostyProject.cs#L598-L635) and [Plugins/FrostyProjectMerger/ProjectMerger.cs L380–449](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/Plugins/FrostyProjectMerger/ProjectMerger.cs#L380-L449).
- `Save` writes v16 normally and v17 for renames. EBX is binary or a custom delta. The extension alone says nothing about the inner profile codec. See [FrostyPlugin/FrostyProject.cs L130–141](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostyPlugin/FrostyProject.cs#L130-L141) and [FrostyPlugin/FrostyProject.cs L290–319](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostyPlugin/FrostyProject.cs#L290-L319).
- Full parity needs a representability check. Existing readers can lose non-ASCII strings, unsupported custom tails cannot be skipped reliably, and project settings omit the mod link. The unchanged single-file spec cannot encode arbitrary new fields. Block lossy conversions with actionable diagnostics. Keep ordinary binary workflows available and distinguish baseline defects from regressions.
- `FrostyModWriter.WriteProject` already consumes live state. Preserve its API and test exported resources across formats. [FrostyPlugin/IO/FrostyModWriter.cs L302–425](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostyPlugin/IO/FrostyModWriter.cs#L302-L425)
- **Executed**. Linux cross-build of the editor succeeded. Manager COM and solution project paths blocked those builds. SDK primitives, profile enumeration and YAML events ran without a game. WPF workflows, historical files, third-party handlers, game deployment and Repairville remain unverified.

## Additional review findings

The fork already provides standalone YAML export in `FrostySdk.IO.EbxYamlWriter`. It skips transient fields and prints display strings. A synthetic string with a colon and hash caused a parser failure. Preserve this export independently and name the proposed project codecs `ProjectEbxYamlReader` and `ProjectEbxYamlWriter`. Chapter 4 covers that distinction. Chapter 13 also demonstrates the PVZ1 project-reader failure on an actual writer-produced inner payload, successful 100,000-element ordinary read and a missing BFN descriptor dependency. These are baseline results to record before refactoring.

## Reading order

- [01 Repository Architecture](01-Repository-Architecture.md)
- [02 Project Lifecycle](02-Project-Lifecycle.md)
- [03 FBProject Format](03-FBProject-Format.md)
- [04 EBX Serialization](04-EBX-Serialization.md)
- [05 Asset And Plugin Compatibility](05-Asset-And-Plugin-Compatibility.md)
- [06 Mod Export Pipeline](06-Mod-Export-Pipeline.md)
- [07 Dual Format Architecture](07-Dual-Format-Architecture.md)
- [08 YAML Specification](08-YAML-Specification.md)
- [09 Editor Integration](09-Editor-Integration.md)
- [10 Conversion And Merging](10-Conversion-And-Merging.md)
- [11 Filesystem And Git](11-Filesystem-And-Git.md)
- [12 Performance And Scalability](12-Performance-And-Scalability.md)
- [13 Build And Test Environment](13-Build-And-Test-Environment.md)
- [14 Validation Strategy](14-Validation-Strategy.md)
- [15 Implementation Roadmap](15-Implementation-Roadmap.md)
- [16 Risks And Open Questions](16-Risks-And-Open-Questions.md)
