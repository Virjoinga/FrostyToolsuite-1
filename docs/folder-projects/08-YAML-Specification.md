# YAML Specification

[Research index](00-Research-Summary.md) · 1.0.7 @ eae6b79b73

## Proposed schema 1

Keep the standalone export [FrostySdk/IO/EbxYamlWriter.cs L48–71](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostySdk/IO/EbxYamlWriter.cs#L48-L71) independent. `ProjectEbxYamlReader` and `ProjectEbxYamlWriter` use a small typed intermediate representation per EBX, streamed to and from YAML events. Direct reflection dumping would expose computed properties and CLR names, mishandle aliases and lose field metadata. A whole-project DOM would hold all text and graphs simultaneously. XML omits transients and uses display values (chapter 4). The intermediate form represents ordered nodes, descriptor keys, typed values and edges. It can be validated before any SDK setter or plugin runs.

```mermaid
flowchart LR
  Graph[EbxAsset] --> Map[Identity map and metadata]
  Map --> IR[Typed nodes and edges]
  IR --> Emit[Canonical YAML events]
  Emit --> Disk[One YAML per EBX]
  Disk --> Parse[Restricted event parser]
  Parse --> Check[Validate against profile schema]
  Check --> Allocate[Allocate all objects]
  Allocate --> Wire[Assign fields and resolve edges]
  Wire --> Compare[Check roots and dependencies]
  Compare --> Graph
```

### Manifest and records

```yaml
format: "frosty-folder"
schema: 1
profile: "PVZBattleforNeighborville"
gameHead: "12345"
createdTicks: "638500000000000000"
settings: "ModSettings/settings.yaml"
```

Values are synthetic. Preserve imported source modified ticks separately as provenance. Keep current local save time in ignored state to avoid touching a shared manifest per edit. If exact current modification time must travel with Git, a tracked update is unavoidable. Decide this with chapter 16 before freezing schema.

```yaml
schema: 1
kind: "ebx"
name: "Gameplay/ExampleSkeleton"
fileGuid: "10000000-0000-4000-8000-000000000001"
added: false
originalName: null
addedBundles: []
links: []
transientOnly: false
userData: ""
payload: "graph"
roots: ["e:20000000-0000-4000-8000-000000000002"]
objects:
  - id: "e:20000000-0000-4000-8000-000000000002"
    type: "SkeletonAsset"
    fields:
      BoneNames:
        kind: "Array"
        element: "CString"
        values: ["root", "on", "001"]
      Hierarchy:
        kind: "Array"
        element: "Int32"
        values: [-1, 0, 1]
```

Illustrative excerpt from a synthetic object. `SkeletonAsset.BoneNames`, `Hierarchy`, `BoneNameHashes`, `LinearTransform` and `Vec3` usage is grounded in [Plugins/SkeletonImportFromXmlPlugin/SkeletonImportFromXml.cs L41–135](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/Plugins/SkeletonImportFromXmlPlugin/SkeletonImportFromXml.cs#L41-L135). No claim that these fields alone constitute an SDK-valid asset. A real file includes every required field from the selected profile. The first object is primary root. Validate roots separately against reference semantics. Exported ID carries instance GUID. Optional explicit type GUID/descriptor hash is required on ambiguous names. For inherited collisions qualify the field key with declaring type and field hash. Duplicate keys always fail.

Additional typed field examples, independent of the skeleton's declared fields. These are values in a codec test corpus.

```yaml
values:
  - {kind: "PointerRef", target: "internal", id: "i:000003"}
  - {kind: "PointerRef", target: "null"}
  - kind: "PointerRef"
    target: "external"
    file: "30000000-0000-4000-8000-000000000003"
    instance: "40000000-0000-4000-8000-000000000004"
  - {kind: "TypeRef", form: "name", value: "Float32"}
  - {kind: "TypeRef", form: "guid", value: "50000000-0000-4000-8000-000000000005"}
  - {kind: "TypeRef", form: "empty"}
  - {kind: "ResourceRef", value: "FFFFFFFFFFFFFFFF"}
  - {kind: "FileRef", value: "Gameplay/Example"}
  - {kind: "BoxedValueRef", type: "UInt32", value: 4294967295}
  - {kind: "Float32", bits: "80000000"}
  - {kind: "Struct", type: "Vec3", fields: {x: 1.25, y: 0.0, z: -2.5}}
```

Inline shorthand for scalars inside structs or arrays is allowed only when declared uniquely by the descriptor. Flow collections are accepted. Writer uses block sequences for objects and large arrays. References in the corpus require matching objects in a real asset.

### Canonical rules

- Use UTF-8 without BOM, LF, final newline, two spaces, one document, no locale-dependent conversions. Fixed schema key order, base before derived, then descriptor field order with ordinal hash/name tie-break. Preserve semantic object, list, root, screenshot and plugin order. Sort only unordered sets. Keep stable local IDs on folder reload and ordinary edits. Initially assign `i:` plus zero-padded ordinal to nonexported objects, allocate unused IDs monotonically, never renumber existing nodes for insertion. Two branches adding the same ID require graph-aware conflict resolution. Internal IDs may be regenerated across binary conversion. Compare graph identity under bijection, never persist CLR hash codes.
- Quote all string values including empty, dates, boolean-like words and leading zeroes. Escape controls, reject invalid Unicode. Explicit null only where contract permits. `CString.IsNull` before implicit conversion, FileRef raw filename, ResourceRef fixed 16 hex digits, Sha1 40 hex, GUID lower D. Keep TypeRef form even if a name looks like a GUID. Check binary ambiguity. [FrostySdk/Ebx/CString.cs L5–21](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostySdk/Ebx/CString.cs#L5-L21) [FrostySdk/Ebx/FileRef.cs L3–16](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostySdk/Ebx/FileRef.cs#L3-L16) [FrostySdk/Ebx/ResourceRef.cs L3–16](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostySdk/Ebx/ResourceRef.cs#L3-L16) [FrostySdk/IO/EbxReader.cs L1194–1210](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostySdk/IO/EbxReader.cs#L1194-L1210)
- Parse decimal integers with invariant exact width/range, 64-bit values as quoted decimal to avoid editor rounding. Enum and flags store numeric bits and type, any label advisory and checked. Boolean lowercase true/false. Float32/64 shortest invariant round-trip decimal except signed zero, infinity and NaNs use exactly 8/16 hex bits. Accept one representation only. Preserve NaN payload. Validate fixed strings against binary byte capacity. Do not trim, normalize or sanitize asset text.
- Struct recursion by declared type. Arrays carry element kind and type even when empty. Preserve order and duplicates. BoxedValueRef carries type, category where relevant, subtype for arrays, concrete class for struct/enum, and typed value. Explicit Inherited sentinel for empty. Validate profile-dependent support per binary writer. Use `EbxFieldMetaAttribute`, type GUID/hash, alignment and reference annotations, never PropertyGrid visibility. [FrostySdk/IO/EbxReaderV2.cs L45–54](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostySdk/IO/EbxReaderV2.cs#L45-L54) [FrostySdk/IO/EbxWriter.cs L2049–2085](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostySdk/IO/EbxWriter.cs#L2049-L2085)
- Allocate with trusted SDK mapping and validate identities before assignment. Resolve internal edges in second pass, external as file/instance pair without loading transitive graphs. Compute dependencies and compare any stored supplemental dependencies. Distinguish file links from EBX pointers. Reject missing target IDs, incompatible types, setter failures, ambiguous fields and dangling required references before session mutation.
- `payload: "none"` for link/membership-only. Plugin delta EBX uses a YAML descriptor with handler key and bounded binary companion, since a ModifiedResource may have no complete graph. Require adapter to edit opaque content. Do not invent a replacement graph. Retain original bytes when an unsupported descriptor is encountered and block conversion/edit until understood.

### Library and safety

[YamlDotNet 16.3.0](https://www.nuget.org/packages/YamlDotNet/16.3.0) ships net8.0 and netstandard2.0 assets. Event API tested under .NET 10 (chapter 13). Prefer Parser/Emitter with explicit schema and byte golden tests. Do not use generic object activation. The inspected SharpYaml 2.1.1 archive contains a netstandard2.0 assembly. Compare [SharpYaml](https://www.nuget.org/packages/SharpYaml) as a possible event alternative only after verifying target assets, diagnostics, ordering and parser limits. A hand-written subset trades dependency size for substantial escaping and interoperability burden. No package selected for installation in the fork. Review maintained versions, license, advisories and ThirdParty deployment before adoption. [FrostyPlugin/FrostyCore.csproj L72–111](https://github.com/Virjoinga/FrostyToolsuite-1/blob/eae6b79b73a115a5ac4eeed70add3fd7d5977d2e/FrostyPlugin/FrostyCore.csproj#L72-L111)

Apply [YAML 1.2.2](https://yaml.org/spec/1.2.2/) syntax with a restrictive schema. Reject tags, anchors, aliases, merge keys, multiple documents, duplicate keys, unexpected fields, conflict markers and noncanonical ambiguous scalars. Bound input bytes, depth, tokens, object counts, list lengths, scalar lengths and cumulative allocations with tested project-scale budgets. Check before growing buffers. Fail closed on newer required schema/features. Keep original document read-only on failure. Report path, line, column, asset, object and field, retain last good session. Support validated reload after repair. Preserve unchanged text including comments by skipping unchanged writes. Canonical rewriting of changed assets may lose comments, so declare comments non-semantic.
