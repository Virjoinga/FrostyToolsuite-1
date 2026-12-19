using FrostySdk;
using FrostySdk.Ebx;
using FrostySdk.IO;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using YamlDotNet.Core;
using YamlDotNet.Core.Events;

namespace Frosty.Core.Projects
{
    internal static partial class ProjectEbxYaml
    {
        // Parse a constrained, per-asset tree so that mappings can be reordered and forward
        // references can be resolved without constructors or assignments during parsing.
        private readonly struct Node(object content, Mark start, bool quoted = false)
        {
            public bool IsNull => !quoted && content is "null";
            public bool Quoted => quoted;
            public InvalidDataException Error(string message) => ProjectYaml.Error(start, message);
            public string Text(bool requireQuotes = true)
            {
                if (content is not string text || quoted != requireQuotes)
                    throw Error(requireQuotes ? "Expected a quoted string." : "Expected a plain scalar.");
                return text;
            }

            public NodeMap Map => content as NodeMap
                ?? throw Error("Expected a mapping.");
            public List<Node> Sequence => content as List<Node> ?? throw Error("Expected a sequence.");
            public Node this[string key] => Map.TryGetValue(key, out Node node)
                ? node : throw Error($"Missing field '{key}'.");

            public void Require(params string[] keys)
            {
                foreach (string key in keys)
                    _ = this[key];
                if (Map.Count != keys.Length)
                    throw Error("Unexpected fields: " + string.Join(", ", Map.Keys.Except(keys).Take(5)));
            }

            public Guid GuidValue() => Guid.TryParseExact(Text(), "D", out Guid result)
                ? result : throw Error("Expected a GUID in D format.");

            public T Kind<T>() where T : struct, Enum => Enum.TryParse(Text(), out T kind)
                && Enum.IsDefined(kind) && kind.ToString() == Text()
                ? kind : throw Error($"Invalid {typeof(T).Name}.");
        }

        // Most mappings hold a handful of keys, so a linear search over an array is cheaper
        // to build and query than a hash table. Large mappings switch to a dictionary.
        private sealed class NodeMap
        {
            private const int LinearLimit = 8;
            private string[] keys = new string[4];
            private Node[] values = new Node[4];
            private Dictionary<string, Node> index;

            public int Count { get; private set; }

            public IEnumerable<string> Keys => keys.Take(Count);

            public bool TryGetValue(string key, out Node value)
            {
                if (index != null)
                    return index.TryGetValue(key, out value);
                for (int i = 0; i < Count; i++)
                    if (string.Equals(keys[i], key, StringComparison.Ordinal))
                    {
                        value = values[i];
                        return true;
                    }
                value = default;
                return false;
            }

            public bool ContainsKey(string key) => TryGetValue(key, out _);

            public void Add(string key, Node value)
            {
                if (ContainsKey(key))
                    throw new ArgumentException($"Duplicate key '{key}'.");
                if (Count == keys.Length)
                {
                    Array.Resize(ref keys, Count * 2);
                    Array.Resize(ref values, Count * 2);
                }
                keys[Count] = key;
                values[Count] = value;
                Count++;
                if (index != null)
                    index.Add(key, value);
                else if (Count > LinearLimit)
                {
                    index = new Dictionary<string, Node>(Count * 2, StringComparer.Ordinal);
                    for (int i = 0; i < Count; i++)
                        index.Add(keys[i], values[i]);
                }
            }
        }

        private sealed class GraphReader
        {
            private readonly Dictionary<string, object> instances = new(StringComparer.Ordinal);
            private readonly HashSet<Guid> imports = new();
            private readonly StructSchema structs = new();
            private readonly Dictionary<string, Type> objectTypes = new(StringComparer.Ordinal);
            private int remaining = MaxNodes;

            public EbxAsset ReadGraph(TextReader text, bool documentOnly)
            {
                var parser = new Parser(text);
                parser.Consume<StreamStart>();
                parser.Consume<DocumentStart>();
                Node root = Parse(parser, 0);
                parser.Consume<DocumentEnd>();
                parser.Consume<StreamEnd>();
                root.Require("schema", "fileGuid", "transientEdit", "dependencies", "objects");
                if (root["schema"].Text(false) != "1")
                    throw root.Error("Unsupported EBX schema, expected 1.");
                Guid file = root["fileGuid"].GuidValue();
                var records = root["objects"].Sequence;
                var objects = new List<object>(documentOnly ? 0 : records.Count);
                var counts = new List<int>(documentOnly ? 0 : records.Count);
                instances.EnsureCapacity(records.Count);
                var exported = new HashSet<Guid>();
                foreach (Node record in records)
                {
                    record.Require("id", "index", "refs", "type", "fields");
                    string id = record["id"].Text();
                    int index = (int)Value(record["index"], typeof(int));
                    int refs = (int)Value(record["refs"], typeof(int));
                    if (refs < 0)
                        throw record.Error("Negative reference count.");
                    Guid guid = Guid.Empty;
                    if (id.StartsWith("e:", StringComparison.Ordinal))
                    {
                        if (!Guid.TryParseExact(id[2..], "D", out guid) || guid == Guid.Empty || !exported.Add(guid))
                            throw record.Error($"Invalid or duplicate exported instance '{id}'.");
                    }
                    else
                    {
                        string expected = "i:" + index.ToString(Invariant);
                        if (id != expected && !(id.StartsWith(expected + ":", StringComparison.Ordinal)
                            && int.TryParse(id.AsSpan(expected.Length + 1), NumberStyles.None, Invariant, out _)))
                            throw record.Error($"Invalid internal instance ID '{id}', expected {expected}.");
                    }
                    string name = record["type"].Text();
                    if (documentOnly)
                    {
                        _ = record["fields"].Map;
                        if (!instances.TryAdd(id, null))
                            throw record.Error($"Duplicate object ID '{id}'.");
                        continue;
                    }
                    if (!objectTypes.TryGetValue(name, out Type type))
                    {
                        type = Resolve(name, EbxFieldType.Pointer);
                        objectTypes.Add(name, type);
                    }
                    ValidateFields(record["fields"], type);
                    if (instances.ContainsKey(id))
                        throw record.Error($"Duplicate object ID '{id}'.");
                    object instance = Activator.CreateInstance(type);
                    instances.Add(id, instance);
                    SetInstanceGuid(instance, new AssetClassGuid(guid, index));
                    objects.Add(instance);
                    counts.Add(refs);
                }
                if (documentOnly)
                {
                    _ = Value(root["transientEdit"], typeof(bool));
                    _ = root["dependencies"].Sequence;
                    return null;
                }
                for (int i = 0; i < records.Count; i++)
                    ReadFields(records[i]["fields"], objects[i]);

                var deps = ReadDependencies(root["dependencies"]);
                EbxAsset asset = EbxGraphAccess.Restore(file, objects, counts, deps);
                asset.TransientEdit = (bool)Value(root["transientEdit"], typeof(bool));
                RememberLocalIds(asset, instances.Select(pair => KeyValuePair.Create(pair.Value, pair.Key)));
                return asset;
            }

            private List<Guid> ReadDependencies(Node node)
            {
                var dependencies = new List<Guid>();
                var untracked = new HashSet<Guid>();
                var tracked = new HashSet<Guid>();
                foreach (Node entry in node.Sequence)
                {
                    if (entry.Quoted)
                    {
                        Guid file = entry.GuidValue();
                        if (!imports.Contains(file) || untracked.Contains(file))
                            throw entry.Error($"Dependency {file} has no matching tracked pointer. Remove it or mark it supplemental.");
                        if (!tracked.Add(file))
                            throw entry.Error($"Duplicate dependency {file}.");
                        dependencies.Add(file);
                    }
                    else if (entry.Map.ContainsKey("supplemental"))
                    {
                        entry.Require("supplemental");
                        Guid file = entry["supplemental"].GuidValue();
                        if (imports.Contains(file))
                            throw entry.Error($"External target {file} must be an ordinary dependency.");
                        if (!tracked.Add(file))
                            throw entry.Error($"Duplicate dependency {file}.");
                        dependencies.Add(file);
                    }
                    else
                    {
                        entry.Require("untracked");
                        Guid file = entry["untracked"].GuidValue();
                        if (!imports.Contains(file) || tracked.Contains(file) || !untracked.Add(file))
                            throw entry.Error($"Invalid untracked pointer declaration {file}.");
                    }
                }
                foreach (Guid file in imports)
                    if (!tracked.Contains(file) && !untracked.Contains(file))
                        throw node.Error($"Add the external target \"{file}\" to dependencies.");
                return dependencies;
            }

            private Node Parse(IParser parser, int depth)
            {
                if (--remaining < 0 || depth > MaxDepth)
                    throw new InvalidDataException("Exceeded EBX YAML size or nesting limit.");
                if (parser.Current is not NodeEvent node || !node.Anchor.IsEmpty || !node.Tag.IsEmpty)
                    throw ProjectYaml.Error(parser.Current?.Start ?? Mark.Empty, "Expected untagged data without anchors or aliases.");
                if (parser.TryConsume(out Scalar scalar))
                {
                    ProjectYaml.CheckScalar(scalar);
                    if (scalar.Value.Length > MaxScalar)
                        throw ProjectYaml.Error(node.Start, "Oversized scalar.");
                    return new Node(scalar.Value, node.Start, scalar.Style != ScalarStyle.Plain);
                }
                if (parser.TryConsume(out MappingStart _))
                {
                    var fields = new NodeMap();
                    while (!parser.TryConsume(out MappingEnd _))
                    {
                        var key = parser.Consume<Scalar>();
                        if (--remaining < 0 || key.Value.Length > 4096 || key.Value is "" or "<<" ||
                            !key.Tag.IsEmpty || !key.Anchor.IsEmpty || fields.ContainsKey(key.Value))
                            throw ProjectYaml.Error(key.Start, $"Invalid or duplicate key '{key.Value[..Math.Min(key.Value.Length, 80)]}'.");
                        fields.Add(key.Value, Parse(parser, depth + 1));
                    }
                    return new Node(fields, node.Start);
                }
                parser.Consume<SequenceStart>();
                var list = new List<Node>();
                while (!parser.TryConsume(out SequenceEnd _))
                    list.Add(Parse(parser, depth + 1));
                return new Node(list, node.Start);
            }

            private static void ValidateFields(Node node, Type type)
            {
                Field[] fields = Describe(type);
                foreach (Field field in fields)
                    if (!node.Map.ContainsKey(field.Key))
                        throw node.Error($"Missing {type.Name}.{field.Key}.");
                if (fields.Length != node.Map.Count)
                    throw node.Error("Unknown SDK fields: " + string.Join(", ",
                        node.Map.Keys.Except(fields.Select(f => f.Key)).Take(5)));
            }

            private void ReadFields(Node node, object instance)
            {
                Field[] fields = Describe(instance.GetType());
                foreach (Field field in fields)
                {
                    try
                    {
                        field.Set(instance, Value(node[field.Key], field.Type));
                    }
                    catch (Exception ex) when (ex is not OutOfMemoryException)
                    {
                        throw new InvalidDataException($"{instance.GetType().Name}.{field.Key}: {ex.Message}", ex);
                    }
                }
            }

            private object Value(Node node, Type type)
            {
                if (node.IsNull)
                {
                    if (type == typeof(PointerRef)) return new PointerRef();
                    if (type == typeof(CString)) return default(CString);
                    if (type == typeof(FileRef)) return default(FileRef);
                    if (type == typeof(string)) return null;
                    throw node.Error($"Null is invalid for {type.Name}.");
                }
                if (type == typeof(string)) return node.Text();
                if (type == typeof(CString)) return new CString(node.Text());
                if (type == typeof(FileRef)) return new FileRef(node.Text());
                if (type == typeof(Guid)) return node.GuidValue();
                if (type == typeof(bool))
                    return node.Text(false) switch
                    {
                        "true" => true,
                        "false" => false,
                        _ => throw node.Error("Expected true or false.")
                    };
                if (type == typeof(Sha1))
                {
                    if (node.Text().Length != 40 || !node.Text().All(Uri.IsHexDigit))
                        throw node.Error("Expected 40 hexadecimal SHA1 digits.");
                    return new Sha1(Convert.FromHexString(node.Text()));
                }
                if (type == typeof(ResourceRef))
                {
                    if (node.Text().Length != 16 || !ulong.TryParse(node.Text(), NumberStyles.AllowHexSpecifier, Invariant, out var rid))
                        throw node.Error("Expected 16 hexadecimal resource ID digits.");
                    return new ResourceRef(rid);
                }
                if (type == typeof(TypeRef))
                {
                    if (node.Map.ContainsKey("guid"))
                    {
                        node.Require("guid");
                        Guid guid = node["guid"].GuidValue();
                        if (guid == Guid.Empty)
                            throw node.Error("Use a name for an empty TypeRef.");
                        return new TypeRef(guid);
                    }
                    node.Require("name");
                    return new TypeRef(node["name"].IsNull ? null : node["name"].Text());
                }
                if (type == typeof(PointerRef))
                {
                    if (node.Map.ContainsKey("ref"))
                    {
                        node.Require("ref");
                        string id = node["ref"].Text();
                        if (!instances.TryGetValue(id, out object target))
                            throw node.Error($"Dangling EBX reference '{id}'.");
                        return new PointerRef(target);
                    }
                    node.Require("file", "instance");
                    Guid file = node["file"].GuidValue();
                    imports.Add(file);
                    return new PointerRef(new EbxImportReference
                    {
                        FileGuid = file,
                        ClassGuid = node["instance"].GuidValue()
                    });
                }
                if (type == typeof(BoxedValueRef))
                {
                    object value = null;
                    if (node.Map.ContainsKey("type"))
                    {
                        node.Require("kind", "element", "category", "type", "value");
                        value = Value(node["value"], ResolveBoxType(node["type"].Text()))
                            ?? throw node.Error("Remove type and value keys for an empty box.");
                    }
                    else
                        node.Require("kind", "element", "category");
                    var box = new BoxedValueRef(value, node["kind"].Kind<EbxFieldType>(),
                        node["element"].Kind<EbxFieldType>(), node["category"].Kind<EbxFieldCategory>());
                    CheckBox(box);
                    return box;
                }
                if (IsList(type))
                {
                    Type element = type.GetGenericArguments()[0];
                    var list = (IList)Activator.CreateInstance(type, node.Sequence.Count);
                    foreach (Node item in node.Sequence)
                        list.Add(Value(item, element));
                    return list;
                }
                if (type.IsEnum)
                    return Enum.ToObject(type, Number(node, Enum.GetUnderlyingType(type)));
                if (type.IsPrimitive)
                    return Number(node, type);
                structs.Validate(type);
                ValidateFields(node, type);
                object instance = Activator.CreateInstance(type);
                ReadFields(node, instance);
                return instance;
            }

            private static object Number(Node node, Type type)
            {
                if (type == typeof(float) || type == typeof(double))
                {
                    if (node.Quoted)
                    {
                        string bits = node.Text();
                        if (bits.StartsWith("bits:", StringComparison.Ordinal))
                        {
                            if (type == typeof(float) && bits.Length == 13 &&
                                int.TryParse(bits.AsSpan(5), NumberStyles.AllowHexSpecifier, Invariant, out int f))
                                return BitConverter.Int32BitsToSingle(f);
                            if (type == typeof(double) && bits.Length == 21 &&
                                long.TryParse(bits.AsSpan(5), NumberStyles.AllowHexSpecifier, Invariant, out long d))
                                return BitConverter.Int64BitsToDouble(d);
                        }
                    }
                    else
                    {
                        string number = node.Text(false);
                        if (type == typeof(float) && float.TryParse(number, NumberStyles.Float, Invariant, out float f) && float.IsFinite(f))
                            return f;
                        if (type == typeof(double) && double.TryParse(number, NumberStyles.Float, Invariant, out double d) && double.IsFinite(d))
                            return d;
                    }
                    throw node.Error($"Invalid {type.Name} scalar or IEEE bit pattern.");
                }
                string text = node.Text(type == typeof(ulong) || type == typeof(long));
                int start = text.StartsWith("-", StringComparison.Ordinal) ? 1 : 0;
                if (text.Length == start || (text.Length > start + 1 && text[start] == '0') ||
                    text.AsSpan(start).ContainsAnyExceptInRange('0', '9'))
                    throw node.Error($"Expected a decimal {type.Name}.");
                try
                {
                    return Convert.ChangeType(text, type, Invariant);
                }
                catch (Exception ex) when (ex is OverflowException or FormatException)
                {
                    throw node.Error($"Value outside the range of {type.Name}.");
                }
            }
        }
    }
}
