using FrostySdk;
using FrostySdk.Ebx;
using FrostySdk.IO;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using YamlDotNet.Core;
using YamlDotNet.Core.Events;

namespace Frosty.Core.Projects
{
    internal static partial class ProjectEbxYaml
    {
        private sealed class GraphWriter
        {
            private readonly Emitter emitter;
            private readonly Dictionary<object, string> ids = new(ReferenceEqualityComparer.Instance);
            private readonly HashSet<Guid> imports = new();
            private readonly StructSchema structs = new();
            private readonly Dictionary<Type, string> objectTypes = new();
            private int remaining = MaxNodes;
            private int depth;

            internal GraphWriter(TextWriter output)
            {
                emitter = new Emitter(output, EmitterSettings.Default
                    .WithBestIndent(2).WithBestWidth(int.MaxValue).WithIndentedSequences().WithNewLine("\n"));
            }

            public void WriteGraph(EbxAsset asset)
            {
                var objects = asset.Objects.ToList();
                if (objects.Count == 0)
                    throw new InvalidDataException("EBX has no root object.");
                int[] indices = AssignIds(asset, objects);

                emitter.Emit(new StreamStart());
                emitter.Emit(new DocumentStart());
                Map();
                Plain("schema"); Plain("1");
                Plain("fileGuid"); Quote(asset.FileGuid.ToString());
                Plain("transientEdit"); Value(asset.TransientEdit);
                Plain("objects"); Sequence();
                for (int i = 0; i < objects.Count; i++)
                {
                    object instance = objects[i];
                    Type type = instance.GetType();
                    if (!objectTypes.TryGetValue(type, out string name))
                    {
                        name = SdkName(type);
                        if (Resolve(name, EbxFieldType.Pointer) != type)
                            throw new InvalidDataException($"Wrong SDK for EBX type {name}.");
                        objectTypes.Add(type, name);
                    }
                    Map();
                    Plain("id"); Quote(ids[instance]);
                    Plain("index"); Value(indices[i]);
                    Plain("refs"); Value(EbxGraphAccess.GetReferenceCount(asset, i));
                    Plain("type"); Quote(name);
                    Plain("fields"); WriteFields(instance);
                    EndMap();
                }
                EndSequence();
                WriteDependencies(asset);
                EndMap();
                emitter.Emit(new DocumentEnd(true));
                emitter.Emit(new StreamEnd());
            }

            public void RememberIds(EbxAsset asset) => RememberLocalIds(asset, ids);

            private int[] AssignIds(EbxAsset asset, List<object> objects)
            {
                var used = new HashSet<string>(StringComparer.Ordinal);
                int[] indices = new int[objects.Count];
                LocalIds.TryGetValue(asset, out var prior);
                ids.EnsureCapacity(objects.Count);

                // IDs can be reused when objects are removed and a new object is appended.
                // Reserve existing IDs before assigning any new local IDs.
                for (int i = 0; i < objects.Count; i++)
                {
                    object instance = objects[i];
                    AssetClassGuid identity = ((dynamic)instance).GetInstanceGuid();
                    indices[i] = identity.InternalId;
                    string id = null;
                    if (identity.IsExported)
                    {
                        id = "e:" + identity.ExportedGuid;
                        if (!used.Add(id))
                            throw new InvalidDataException($"Duplicate exported EBX instance {id}.");
                    }
                    else if (prior != null && prior.TryGetValue(instance, out string previous))
                    {
                        string prefix = "i:" + identity.InternalId.ToString(Invariant);
                        if ((previous == prefix || previous.StartsWith(prefix + ":", StringComparison.Ordinal)) &&
                            used.Add(previous))
                            id = previous;
                    }
                    if (!ids.TryAdd(instance, id))
                        throw new InvalidDataException($"Repeated object in EBX instance table at position {i}.");
                }
                var nextSuffix = new Dictionary<int, int>();
                for (int i = 0; i < objects.Count; i++)
                {
                    object instance = objects[i];
                    if (ids[instance] != null)
                        continue;
                    string id = "i:" + indices[i].ToString(Invariant);
                    if (!used.Add(id))
                    {
                        string prefix = id + ":";
                        int suffix = Math.Max(i, nextSuffix.GetValueOrDefault(indices[i]));
                        do { id = prefix + (suffix++).ToString(Invariant); } while (!used.Add(id));
                        nextSuffix[indices[i]] = suffix;
                    }
                    ids[instance] = id;
                }
                return indices;
            }

            // The SDK list can include extra dependencies supplied by an editor, or omit
            // imports (e.g. RIFF). Preserve these differences explicitly so editing a pointer
            // without updating its dependency can never silently change the loaded graph.
            private void WriteDependencies(EbxAsset asset)
            {
                Plain("dependencies"); Sequence();
                var tracked = new HashSet<Guid>();
                foreach (Guid file in asset.Dependencies)
                {
                    if (!tracked.Add(file))
                        throw new InvalidDataException($"Duplicate dependency {file}.");
                    if (imports.Contains(file))
                    {
                        Quote(file.ToString());
                    }
                    else
                    {
                        Map();
                        Plain("supplemental"); Quote(file.ToString());
                        EndMap();
                    }
                }
                foreach (Guid file in imports.Where(f => !tracked.Contains(f)).Order())
                {
                    Map();
                    Plain("untracked"); Quote(file.ToString());
                    EndMap();
                }
                EndSequence();
            }

            private void WriteFields(object instance)
            {
                Map();
                foreach (Field field in Describe(instance.GetType()))
                {
                    Quote(field.Key);
                    try
                    {
                        object value = field.Get(instance);
                        if (value == null && field.Type != typeof(string))
                            throw new InvalidDataException($"Null is invalid for {field.Type.Name}.");
                        if (value != null && value.GetType() != field.Type)
                            throw new InvalidDataException($"Expected {field.Type.Name}, found {value.GetType().Name}.");
                        Value(value);
                    }
                    catch (Exception ex) when (ex is not OutOfMemoryException)
                    {
                        throw new InvalidDataException($"{instance.GetType().Name}.{field.Key}: {ex.Message}", ex);
                    }
                }
                EndMap();
            }

            private void Value(object value)
            {
                switch (value)
                {
                    case null: Plain("null"); break;
                    case bool b: Plain(b ? "true" : "false"); break;
                    case string s: Quote(s); break;
                    case CString c: Quote(c.IsNull() ? null : (string)c); break;
                    case FileRef file: Quote((string)file); break;
                    case ResourceRef resource: Quote(((ulong)resource).ToString("X16", Invariant)); break;
                    case Sha1 hash: Quote(hash.ToString()); break;
                    case Guid guid: Quote(guid.ToString()); break;
                    case Enum e: Plain(e.ToString("D")); break;
                    case long or ulong: Quote(Convert.ToString(value, Invariant)); break;
                    case int or uint or short or ushort or byte or sbyte:
                        Plain(Convert.ToString(value, Invariant));
                        break;
                    case float f:
                        int bits32 = BitConverter.SingleToInt32Bits(f);
                        if (!float.IsFinite(f) || bits32 == int.MinValue)
                            Quote("bits:" + bits32.ToString("X8", Invariant));
                        else
                            Plain(f.ToString("R", Invariant));
                        break;
                    case double d:
                        long bits64 = BitConverter.DoubleToInt64Bits(d);
                        if (!double.IsFinite(d) || bits64 == long.MinValue)
                            Quote("bits:" + bits64.ToString("X16", Invariant));
                        else
                            Plain(d.ToString("R", Invariant));
                        break;
                    case TypeRef type:
                        Map();
                        if (type.Guid == Guid.Empty)
                        {
                            Plain("name"); Quote(type.Name);
                        }
                        else
                        {
                            Plain("guid"); Quote(type.Guid.ToString());
                        }
                        EndMap();
                        break;
                    case PointerRef pointer:
                        WritePointer(pointer);
                        break;
                    case BoxedValueRef boxed:
                        CheckBox(boxed);
                        Map();
                        Plain("kind"); Quote(boxed.Type.ToString());
                        Plain("element"); Quote(boxed.ArrayType.ToString());
                        Plain("category"); Quote(boxed.Category.ToString());
                        if (boxed.Value != null)
                        {
                            Plain("type"); Quote(BoxType(boxed.Value.GetType()));
                            Plain("value"); Value(boxed.Value);
                        }
                        EndMap();
                        break;
                    case IList list when IsList(value.GetType()):
                        Sequence();
                        Type element = value.GetType().GetGenericArguments()[0];
                        foreach (object item in list)
                        {
                            if (item == null && element != typeof(string))
                                throw new InvalidDataException($"Null is invalid for {element.Name} array elements.");
                            if (item != null && item.GetType() != element)
                                throw new InvalidDataException($"Expected list of {element.Name}, found {item.GetType().Name}.");
                            Value(item);
                        }
                        EndSequence();
                        break;
                    default:
                        structs.Validate(value.GetType());
                        WriteFields(value);
                        break;
                }
            }

            private void WritePointer(PointerRef pointer)
            {
                if (pointer.Type == PointerRefType.Null)
                {
                    Plain("null");
                    return;
                }
                Map();
                if (pointer.Type == PointerRefType.Internal)
                {
                    if (pointer.Internal == null || !ids.TryGetValue(pointer.Internal, out string id))
                        throw new InvalidDataException("EBX pointer targets an object outside the instance table.");
                    Plain("ref"); Quote(id);
                }
                else if (pointer.Type == PointerRefType.External)
                {
                    imports.Add(pointer.External.FileGuid);
                    Plain("file"); Quote(pointer.External.FileGuid.ToString());
                    Plain("instance"); Quote(pointer.External.ClassGuid.ToString());
                }
                else
                    throw new InvalidDataException($"Unsupported pointer kind {pointer.Type}.");
                EndMap();
            }

            private void Emit(NodeEvent node)
            {
                if (--remaining < 0 || depth > MaxDepth)
                    throw new InvalidDataException("EBX exceeds YAML size or nesting limits.");
                emitter.Emit(node);
            }

            private void Map()
            {
                Emit(new MappingStart(AnchorName.Empty, TagName.Empty, true, MappingStyle.Block));
                depth++;
            }

            private void Sequence()
            {
                Emit(new SequenceStart(AnchorName.Empty, TagName.Empty, true, SequenceStyle.Block));
                depth++;
            }

            private void EndMap() { depth--; emitter.Emit(new MappingEnd()); }
            private void EndSequence() { depth--; emitter.Emit(new SequenceEnd()); }
            private void Plain(string value) =>
                Emit(new Scalar(AnchorName.Empty, TagName.Empty, value, ScalarStyle.Plain, true, false));

            private void Quote(string value)
            {
                if (value == null)
                {
                    Plain("null");
                    return;
                }
                if (value.Length > MaxScalar)
                    throw new InvalidDataException("Oversized EBX string.");
                Utf8.GetByteCount(value);
                Emit(new Scalar(AnchorName.Empty, TagName.Empty, value, ScalarStyle.DoubleQuoted, false, true));
            }
        }
    }
}
