# Folder EBX graph schema 1

The [folder store](PROJECT_FORMAT.md) keeps asset identity, bundles and links in a sidecar. For a full graph, the sibling `.yaml` contains only the editable [EbxAsset](../../FrostySdk/IO/EbxReader.cs). Membership-only entries need no graph. A plugin delta with no full graph uses its own binary payload. The standalone XML, standalone YAML export, project binary and runtime EBX codecs retain their own formats.

[ProjectEbxYaml](../../FrostyPlugin/Projects/Yaml/ProjectEbxYaml.cs) uses the selected SDK as a schema. This supersedes the examples in [research chapter 8](08-YAML-Specification.md). Field kinds and array element types come from SDK declarations. Only boxed values require explicit payload type names. No CLR assembly names, generated object hash codes or YAML anchors are needed.

## Document

This synthetic BFN `DataContainer` is a complete minimal graph. A game asset must also satisfy its editor and game-specific constraints.

```yaml
schema: 1
fileGuid: "7f83e1a9-f314-4f66-82a2-90a25469691c"
transientEdit: false
objects:
  - id: "e:bbfde424-512b-4317-8e7a-c48857f70a79"
    index: 0
    refs: 0
    type: "DataContainer"
    fields: {}
dependencies: []
```

- Preserve the ordered dependency GUID list and object sequence. The first object is the primary root. Other objects with zero reference counts are also roots. Counts must be nonnegative. The `transientEdit` flag belongs to the asset graph.
- `index` preserves `AssetClassGuid.InternalId` even on exported objects. Exported IDs use `e:` plus the nonzero instance GUID. Local IDs use `i:` plus the internal ID in decimal. When internal IDs repeat after editing, subsequent duplicates get a colon and their zero-based object position. Such suffixes may change after a reorder. Every reference in a document must use the same exact ID as its target.
- `type` names a concrete class in the active generated SDK, with a `Reflection.` prefix where applicable. `fields` must contain exactly its inherited and declared EBX fields, including hidden and transient values. Instance GUIDs live in the object record. Repeated property names are qualified with the declaring type and a dot.
- The [writer](../../FrostyPlugin/Projects/Yaml/ProjectEbxYaml.Writer.cs) uses base-to-derived order, then metadata offset and ordinal property name per class. It reads generated backing fields where available to avoid display getters and side effects. The [reader](../../FrostyPlugin/Projects/Yaml/ProjectEbxYaml.Reader.cs) accepts mapping reordering, creates all instances before binding fields and resolves shared, cyclic and forward references by identity.
- [EbxGraphAccess](../../FrostySdk/IO/EbxGraphAccess.cs) restores the supplied counts and dependencies without calling `EbxAsset.Update()`, which can prune objects. Binary file offsets have no equivalent in YAML and start empty. When editing pointer topology externally, maintain counts and dependencies too. The reader validates local targets and shape. It cannot establish that external GUIDs exist in a game installation or that the manually supplied counts reflect all reference semantics. Prefer the editor for topology changes.

## Dependencies and external edits

The writer records every external pointer file, including targets in nested fields, arrays and boxed values. Keep one ordinary quoted file GUID in `dependencies` for each referenced file. If you change the last pointer to a file, update the corresponding list entry. If you retain other pointers to the old file, keep the old entry and add the new file GUID. Unmatched ordinary entries, missing pointer targets in the list and contradictory markers fail validation.

There are two exceptional cases. An editor can add a dependency without an external pointer. Such a record uses `supplemental` and still participates in SDK dependency ordering. Conversely an existing graph may have imported files outside the SDK list, as can happen with the [RIFF reader](../../FrostySdk/IO/EbxReaderRiff.cs). An `untracked` entry preserves the pointer without adding a new SDK dependency. Only use this marker to preserve an existing omission. The writer emits untracked targets last, in GUID order.

```yaml
dependencies:
  - "10000000-0000-4000-8000-000000000001"
  - supplemental: "30000000-0000-4000-8000-000000000003"
  - untracked: "40000000-0000-4000-8000-000000000004"
```

## Field values

For example, these are excerpts from a BFN `SkeletonAsset` field map. Retain all other fields when editing.

```yaml
"BoneNames":
  - "root"
  - "on"
  - "001"
"Hierarchy":
  - -1
  - 0
  - 1
```

| SDK type | Schema 1 value |
| --- | --- |
| Boolean | Plain `true` or `false` |
| Signed and unsigned integers | Invariant decimal, within declared range, no leading zeroes. Quote 64-bit values, e.g. `"18446744073709551615"` |
| SDK enum and flags | Numeric value in underlying integer width, preserving unknown bit combinations |
| Float32 and Float64 | Invariant round-trip decimal. Negative zero, infinities and NaNs use quoted IEEE bits such as `"bits:80000000"` or `"bits:7FF8000000000001"` |
| String, CString, FileRef | Quoted text, including ambiguous values. Plain `null` distinguishes absent from empty `""`. No trimming |
| Guid, Sha1, ResourceRef | Quoted hyphenated GUID, 40 hex digits or 16 hex digits respectively |
| TypeRef | `{name: "Float32"}`, `{name: ""}` or `{guid: "10000000-0000-4000-8000-000000000001"}`. A GUID-looking name stays a name. The SDK resolves a GUID's display name |
| PointerRef | `null`, `{ref: "i:42"}` or `{file: "10000000-0000-4000-8000-000000000001", instance: "20000000-0000-4000-8000-000000000002"}` |
| Struct | Inline field mapping, recursively following the declared SDK type |
| Array | Ordered sequence, including duplicates. Empty arrays use `[]` |

A `BoxedValueRef` preserves type, array subtype and category separately to support both ordinary and RIFF reader conventions. A box without a payload omits both `type` and `value`. A populated box adds the concrete payload type and its corresponding data.

```yaml
kind: "Array"
element: "Int32"
category: "ArrayType"
type: "Array:Int32"
value: [0, 1, -1]
```

Payload names include the primitive names in `ProjectEbxYaml.Primitives`, `Struct:Vec3`, `Enum:FieldAccessType` and lists prefixed with `Array:`. Delegate payloads use `TypeRef`, mirroring `EbxReader.ReadField`. The codec checks the actual payload against its declared kind and requires a matching SDK struct or enum descriptor. A value representable in the graph may still encounter restrictions from a particular binary EBX writer or game profile.

## Editing and safety

Use one UTF-8 document per graph. The emitter writes no BOM, LF, two-space indentation, quoted strings and a final newline. Flow collections are accepted. Comments and formatting may disappear on a canonical rewrite. Resolve Git conflict markers before opening. Reopen after external edits and verify the result against the active profile.

The YamlDotNet event parser rejects duplicate keys, tags, anchors, aliases, merge keys, unknown or missing fields, invalid scalars, dangling local references, duplicate identities and unsupported schemas. Type lookup is restricted to SDK names and matching EBX metadata. Schema 1 bounds each graph at 256 MiB, eight million YAML nodes including keys, depth 128, scalar length 16,777,216 UTF-16 code units and key length 4,096. Boxed type descriptors allow up to 16 nested array prefixes. Parsing uses memory for an intermediate tree for one graph in addition to the SDK objects. These limits do not guarantee sufficient free memory for every accepted asset.

[GraphTests](../../Tests/ProjectCompatibility/GraphTests.cs) uses generated BFN and PVZ1 types with synthetic data. The PVZ1 fixture writes a project with two shared internal pointers, a null pointer and an external pointer. It verifies binary → folder → binary byte equality. A sparse internal index can change during binary encoding because the reader assigns stream positions. [BinaryGraphVerifier](../../FrostyPlugin/Projects/Binary/BinaryGraphVerifier.cs) therefore checks exported GUIDs, root membership and one-to-one object correspondence while allowing local renumbering. See [testing](TESTING.md) for execution. Validate profile-specific binary conversion and game behavior separately.
