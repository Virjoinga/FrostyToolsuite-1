using FrostySdk;
using FrostySdk.Attributes;
using FrostySdk.Ebx;
using FrostySdk.IO;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;

namespace Frosty.Core.Projects
{
    // Bind only through the selected profile's generated EBX schema. Neither CLR names nor
    // assembly names from a project are passed to an object deserializer.
    internal static partial class ProjectEbxYaml
    {
        private const int MaxBytes = 256 * 1024 * 1024;
        private const int MaxNodes = 8_000_000;
        private const int MaxDepth = 128;
        private const int MaxScalar = 16 * 1024 * 1024;
        private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;
        private static readonly UTF8Encoding Utf8 = new(false, true);
        private static readonly ConcurrentDictionary<Type, Field[]> Fields = new();
        // Attributes of a loaded type never change, so checking them once per type is safe even
        // across SDKs. The name lookup itself still goes through TypeLibrary every time.
        private static readonly ConcurrentDictionary<Type, EbxFieldType?> ClassKinds = new();
        private static readonly ConcurrentDictionary<Type, Action<object, AssetClassGuid>> GuidSetters = new();
        private static readonly ConcurrentDictionary<Type, Func<object, AssetClassGuid>> GuidGetters = new();

        private static EbxFieldType? ClassKind(Type type) =>
            ClassKinds.GetOrAdd(type, t => t.GetCustomAttribute<EbxClassMetaAttribute>()?.Type);

        // Generated SDK root classes declare these methods. A compiled delegate per type avoids
        // rebinding a dynamic call site for every object.
        private static MethodInfo InstanceGuidMethod(Type type, string name, Type[] parameters) =>
            type.GetMethod(name, BindingFlags.Public | BindingFlags.Instance, parameters)
            ?? throw new InvalidDataException($"EBX type {type.Name} has no {name} method.");

        private static void SetInstanceGuid(object instance, AssetClassGuid guid) =>
            GuidSetters.GetOrAdd(instance.GetType(), t =>
            {
                var target = Expression.Parameter(typeof(object));
                var value = Expression.Parameter(typeof(AssetClassGuid));
                var method = InstanceGuidMethod(t, "SetInstanceGuid", [typeof(AssetClassGuid)]);
                return Expression.Lambda<Action<object, AssetClassGuid>>(
                    Expression.Call(Expression.Convert(target, t), method, value), target, value).Compile();
            })(instance, guid);

        private static AssetClassGuid GetInstanceGuid(object instance) =>
            GuidGetters.GetOrAdd(instance.GetType(), t =>
            {
                var target = Expression.Parameter(typeof(object));
                var method = InstanceGuidMethod(t, "GetInstanceGuid", Type.EmptyTypes);
                if (method.ReturnType != typeof(AssetClassGuid))
                    throw new InvalidDataException($"EBX type {t.Name} has an unexpected GetInstanceGuid method.");
                return Expression.Lambda<Func<object, AssetClassGuid>>(
                    Expression.Call(Expression.Convert(target, t), method), target).Compile();
            })(instance);
        private static readonly ConditionalWeakTable<EbxAsset, ConditionalWeakTable<object, string>> LocalIds = new();

        private static void RememberLocalIds(EbxAsset asset, IEnumerable<KeyValuePair<object, string>> ids)
        {
            ConditionalWeakTable<object, string> previous = null;
            foreach (var (instance, id) in ids)
                if (id.StartsWith("i:", StringComparison.Ordinal))
                {
                    previous ??= LocalIds.GetOrCreateValue(asset);
                    previous.AddOrUpdate(instance, id);
                }
        }

        private static readonly Dictionary<string, Type> Primitives = new()
        {
            ["Int8"] = typeof(sbyte), ["UInt8"] = typeof(byte),
            ["Int16"] = typeof(short), ["UInt16"] = typeof(ushort),
            ["Int32"] = typeof(int), ["UInt32"] = typeof(uint),
            ["Int64"] = typeof(long), ["UInt64"] = typeof(ulong),
            ["Float32"] = typeof(float), ["Float64"] = typeof(double),
            ["Boolean"] = typeof(bool), ["String"] = typeof(string),
            ["Guid"] = typeof(Guid), ["Sha1"] = typeof(Sha1),
            ["Pointer"] = typeof(PointerRef), ["ResourceRef"] = typeof(ResourceRef),
            ["FileRef"] = typeof(FileRef), ["CString"] = typeof(CString),
            ["TypeRef"] = typeof(TypeRef), ["BoxedValueRef"] = typeof(BoxedValueRef)
        };
        private static readonly Dictionary<Type, string> PrimitiveNames =
            Primitives.ToDictionary(pair => pair.Value, pair => pair.Key);

        // Check each buffered UTF-8 write before MemoryStream can grow past the limit.
        private sealed class GraphBuffer : MemoryStream
        {
            public override void Write(byte[] buffer, int offset, int count)
            {
                ValidateSize(count);
                base.Write(buffer, offset, count);
            }

            public override void Write(ReadOnlySpan<byte> buffer)
            {
                ValidateSize(buffer.Length);
                base.Write(buffer);
            }

            private void ValidateSize(int count)
            {
                if (Position + count > MaxBytes)
                    throw new InvalidDataException($"EBX YAML exceeds {MaxBytes} bytes.");
            }
        }

        public static byte[] Write(EbxAsset asset)
        {
            ArgumentNullException.ThrowIfNull(asset);
            using var output = new GraphBuffer();
            GraphWriter writer;
            using (var text = new StreamWriter(output, Utf8, 16384, leaveOpen: true))
            {
                writer = new GraphWriter(text);
                writer.WriteGraph(asset);
            }
            writer.RememberIds(asset);
            return output.ToArray();
        }

        public static EbxAsset Read(byte[] yaml) => Read(yaml, false);

        internal static void ValidateDocument(byte[] yaml) => Read(yaml, true);

        private static EbxAsset Read(byte[] yaml, bool documentOnly)
        {
            ArgumentNullException.ThrowIfNull(yaml);
            if (yaml.Length > MaxBytes)
                throw new InvalidDataException($"EBX YAML exceeds {MaxBytes} bytes.");
            try
            {
                using var stream = new MemoryStream(yaml, writable: false);
                using var text = new StreamReader(stream, Utf8, detectEncodingFromByteOrderMarks: false);
                return new GraphReader().ReadGraph(text, documentOnly);
            }
            catch (YamlDotNet.Core.YamlException ex)
            {
                throw ProjectYaml.SyntaxError(ex);
            }
            catch (Exception ex) when (ex is DecoderFallbackException or FormatException or OverflowException)
            {
                throw new InvalidDataException($"Invalid EBX YAML value: {ex.Message}", ex);
            }
        }

        private sealed record Field(string Key, PropertyInfo Property, FieldInfo Storage)
        {
            public Type Type => Property.PropertyType;
            public object Get(object instance) => Storage != null
                ? Storage.GetValue(instance)
                : Property.GetValue(instance);

            public void Set(object instance, object value)
            {
                if (Storage != null)
                    Storage.SetValue(instance, value);
                else
                    Property.SetValue(instance, value);
            }
        }

        private static Field[] Describe(Type type) => Fields.GetOrAdd(type, t =>
        {
            var result = new List<Field>();
            var hierarchy = new Stack<Type>();
            for (Type current = t; current != null && current != typeof(object); current = current.BaseType)
                hierarchy.Push(current);
            foreach (Type current in hierarchy)
            {
                const BindingFlags flags = BindingFlags.Instance | BindingFlags.DeclaredOnly;
                foreach (PropertyInfo p in current.GetProperties(flags | BindingFlags.Public)
                    .OrderBy(p => p.GetCustomAttribute<EbxFieldMetaAttribute>()?.Offset)
                    .ThenBy(p => p.Name, StringComparer.Ordinal))
                {
                    if (p.Name == "__InstanceGuid" && p.PropertyType == typeof(AssetClassGuid))
                        continue;
                    if (!p.IsDefined(typeof(EbxFieldMetaAttribute)) || p.GetIndexParameters().Length != 0)
                        throw new InvalidDataException($"Missing EBX metadata on {current.Name}.{p.Name}.");

                    // Generated SDK getters can synthesize display names or resolve hashes, and
                    // setters can change other properties. Snapshot the actual stored field.
                    string name = p.Name == "__Id" ? "__id" : "_" + p.Name;
                    FieldInfo storage = current.GetField(name, flags | BindingFlags.NonPublic);
                    if (storage != null && (storage.FieldType != p.PropertyType || storage.IsInitOnly))
                        throw new InvalidDataException($"Unexpected SDK field layout for {current.Name}.{p.Name}.");
                    if (storage == null && (!p.CanWrite || !p.CanRead))
                        throw new InvalidDataException($"Cannot restore {current.Name}.{p.Name}.");
                    result.Add(new Field(p.Name, p, storage));
                }
            }
            var repeated = result.GroupBy(f => f.Key).Where(g => g.Count() > 1).Select(g => g.Key).ToHashSet();
            return result.Select(f => repeated.Contains(f.Key)
                ? f with { Key = f.Property.DeclaringType.Name + "." + f.Key }
                : f).ToArray();
        });

        private static bool IsList(Type t) => t.IsGenericType && t.GetGenericTypeDefinition() == typeof(List<>);

        private static string SdkName(Type type)
        {
            if (type.Namespace == "FrostySdk.Ebx.Reflection")
                return "Reflection." + type.Name;
            if (type.Namespace != "FrostySdk.Ebx")
                throw new InvalidDataException($"Unexpected EBX type {type.Name}.");
            return type.Name;
        }

        private static Type Resolve(string name, EbxFieldType expected)
        {
            if (name.Length > 1035)
                throw new InvalidDataException("SDK type name exceeds the length limit.");
            string identifier = name.StartsWith("Reflection.", StringComparison.Ordinal) ? name[11..] : name;
            if (identifier.Length == 0 || identifier.Length > 1024 ||
                identifier.Any(c => !char.IsLetterOrDigit(c) && c != '_'))
                throw new InvalidDataException($"Invalid SDK type name '{name}'.");
            Type type = TypeLibrary.GetType(name);
            if (type == null || type.IsAbstract || type.IsGenericType ||
                SdkName(type) != name || ClassKind(type) != expected)
                throw new InvalidDataException($"Unknown {expected} type '{name}' for the active SDK.");
            return type;
        }

        // Resolve a repeated struct just once per graph. A process-wide name cache would
        // risk accepting a type from a previously selected SDK.
        private sealed class StructSchema
        {
            private readonly HashSet<Type> verified = new();

            public void Validate(Type type)
            {
                if (verified.Add(type) && Resolve(SdkName(type), EbxFieldType.Struct) != type)
                    throw new InvalidDataException($"Wrong SDK for EBX struct {type.Name}.");
            }
        }

        // Boxed values are the only fields for which the SDK property type alone is insufficient.
        private static string BoxType(Type type, int depth = 0)
        {
            if (depth > 16)
                throw new InvalidDataException("Excessive nested boxed array depth.");
            if (IsList(type))
                return "Array:" + BoxType(type.GetGenericArguments()[0], depth + 1);
            if (PrimitiveNames.TryGetValue(type, out string name))
                return name;
            var kind = type.IsEnum ? EbxFieldType.Enum : EbxFieldType.Struct;
            string sdkName = SdkName(type);
            if (Resolve(sdkName, kind) != type)
                throw new InvalidDataException($"Wrong SDK for boxed {sdkName}.");
            return kind + ":" + sdkName;
        }

        private static Type ResolveBoxType(string name, int depth = 0)
        {
            if (depth > 16)
                throw new InvalidDataException("Excessive nested boxed array depth.");
            if (name.Length > 1200)
                throw new InvalidDataException("Boxed type name exceeds the length limit.");
            if (Primitives.TryGetValue(name, out Type known))
                return known;
            if (name.StartsWith("Array:", StringComparison.Ordinal))
                return typeof(List<>).MakeGenericType(ResolveBoxType(name[6..], depth + 1));
            if (name.StartsWith("Enum:", StringComparison.Ordinal))
                return Resolve(name[5..], EbxFieldType.Enum);
            if (name.StartsWith("Struct:", StringComparison.Ordinal))
                return Resolve(name[7..], EbxFieldType.Struct);
            throw new InvalidDataException($"Unknown boxed EBX value type '{name}'.");
        }

        private static void CheckBox(BoxedValueRef value)
        {
            if (!Enum.IsDefined(value.Type) || !Enum.IsDefined(value.ArrayType) || !Enum.IsDefined(value.Category))
                throw new InvalidDataException("Unknown boxed EBX kind, array kind or category.");
            if (value.Value == null)
            {
                // RIFF may carry just an element descriptor when ClassRef is absent.
                if (value.Type != EbxFieldType.Inherited && value.Category != EbxFieldCategory.ArrayType)
                    throw new InvalidDataException($"Missing boxed {value.Type} payload.");
                return;
            }
            // RIFF may store the element kind in Type and signal the array in Category.
            bool array = value.Type == EbxFieldType.Array || value.Category == EbxFieldCategory.ArrayType;
            Type actual = value.Value.GetType();
            if (array != IsList(actual))
                throw new InvalidDataException("Boxed EBX array shape disagrees with its type.");
            var expected = array ? value.ArrayType : value.Type;
            if (array)
                actual = actual.GetGenericArguments()[0];
            // EbxReader.ReadField represents delegates using TypeRef.
            if (expected == EbxFieldType.Delegate && actual == typeof(TypeRef))
                return;
            string kind = BoxType(actual).Split(':')[0];
            if (kind != expected.ToString())
                throw new InvalidDataException($"Boxed EBX value is {kind}, expected {expected}.");
        }
    }
}
