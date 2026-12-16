using FrostySdk.Attributes;
using FrostySdk.Ebx;
using FrostySdk.IO;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace Frosty.Core.Projects
{
    // Used on folder -> single-file conversions, where the binary writer may sort instances,
    // omit a field or narrow a value. Internal IDs may change, but shared object identity may not.
    internal sealed class BinaryGraphVerifier
    {
        private readonly Dictionary<object, object> m_objects = new(ReferenceEqualityComparer.Instance);
        private readonly HashSet<object> m_targets = new(ReferenceEqualityComparer.Instance);
        private readonly Queue<(object Source, object Target)> m_pending = new();
        private readonly Dictionary<Type, PropertyInfo[]> m_fields = new();

        internal static void Verify(EbxAsset source, EbxAsset target, IReadOnlyList<object> written = null)
        {
            if (source.FileGuid != target.FileGuid || source.Objects.Count() != target.Objects.Count() ||
                !source.Dependencies.ToHashSet().SetEquals(target.Dependencies))
                throw new InvalidDataException("The .fbproject codec changed file identity, object count or dependencies.");

            var verifier = new BinaryGraphVerifier();
            verifier.Link(source.RootObject, target.RootObject, "root");
            if (written != null)
            {
                var decoded = target.Objects.ToArray();
                if (written.Count != decoded.Length)
                    throw Difference("object table");
                for (int i = 0; i < decoded.Length; i++)
                    verifier.Link(written[i], decoded[i], "object table");
            }
            var exports = target.ExportedObjects.ToDictionary(ExportedId);
            foreach (object node in source.ExportedObjects)
            {
                if (!exports.TryGetValue(ExportedId(node), out object match))
                    throw new InvalidDataException($"Missing exported EBX instance {ExportedId(node)}.");
                verifier.Link(node, match, "exports");
            }
            verifier.ComparePending();

            // Detached, non-exported roots have no GUID. The binary writer groups them by type.
            var unmatched = target.RootObjects.Where(o => !verifier.m_targets.Contains(o))
                .GroupBy(o => o.GetType()).ToDictionary(g => g.Key, g => new Queue<object>(g));
            foreach (object root in source.RootObjects)
            {
                if (verifier.m_objects.ContainsKey(root))
                    continue;
                if (!unmatched.TryGetValue(root.GetType(), out var candidates) || !candidates.TryDequeue(out object match))
                    throw new InvalidDataException($"Unmatched root {root.GetType().Name}.");
                verifier.Link(root, match, "roots");
            }
            verifier.ComparePending();

            if (source.Objects.Any(o => !verifier.m_objects.ContainsKey(o)) ||
                target.Objects.Any(o => !verifier.m_targets.Contains(o)) ||
                !source.RootObjects.Select(o => verifier.m_objects[o]).ToHashSet(ReferenceEqualityComparer.Instance).SetEquals(target.RootObjects))
                throw new InvalidDataException("The .fbproject codec changed EBX reachability or root membership.");
        }

        private static Guid ExportedId(object obj) => ((AssetClassGuid)((dynamic)obj).GetInstanceGuid()).ExportedGuid;

        private void Link(object source, object target, string path)
        {
            if (m_objects.TryGetValue(source, out object mapped))
            {
                if (!ReferenceEquals(mapped, target))
                    throw Difference(path);
                return;
            }
            if (source.GetType() != target.GetType() || !m_targets.Add(target) || ExportedId(source) != ExportedId(target))
                throw Difference(path);

            m_objects.Add(source, target);
            m_pending.Enqueue((source, target));
        }

        private void ComparePending()
        {
            while (m_pending.TryDequeue(out var pair))
                CompareFields(pair.Source, pair.Target, pair.Source.GetType().Name);
        }

        private void CompareFields(object source, object target, string path)
        {
            Type type = source.GetType();
            if (!m_fields.TryGetValue(type, out PropertyInfo[] fields))
            {
                var properties = new List<PropertyInfo>();
                for (Type current = type; current != null; current = current.BaseType)
                {
                    foreach (var field in current.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
                    {
                        // Link checks the exported GUID and the bijection of object identities.
                        // The binary reader assigns a fresh internal index in stream order.
                        if (field.Name == "__InstanceGuid" && field.PropertyType == typeof(AssetClassGuid))
                            continue;
                        if (field.IsDefined(typeof(EbxFieldMetaAttribute)))
                            properties.Add(field);
                    }
                }
                m_fields.Add(type, fields = properties.ToArray());
            }
            foreach (PropertyInfo field in fields)
                Compare(field.GetValue(source), field.GetValue(target), path + "." + field.Name);
        }

        private void Compare(object source, object target, string path)
        {
            if (ReferenceEquals(source, target))
                return;
            if (source == null || source.GetType() != target?.GetType())
                throw Difference(path);

            switch (source)
            {
                case PointerRef pointer:
                    PointerRef other = (PointerRef)target;
                    if (pointer.Type != other.Type || pointer.External != other.External)
                        throw Difference(path);
                    if (pointer.Type == PointerRefType.Internal)
                        Link(pointer.Internal, other.Internal, path);
                    break;
                case IList list:
                    IList counterpart = (IList)target;
                    if (list.Count != counterpart.Count)
                        throw Difference(path);
                    for (int i = 0; i < list.Count; i++)
                        Compare(list[i], counterpart[i], $"{path}[{i}]");
                    break;
                case BoxedValueRef box:
                    BoxedValueRef otherBox = (BoxedValueRef)target;
                    if (box.Type != otherBox.Type || box.ArrayType != otherBox.ArrayType || box.Category != otherBox.Category)
                        throw Difference(path);
                    Compare(box.Value, otherBox.Value, path);
                    break;
                case TypeRef reference:
                    if (reference.Guid != ((TypeRef)target).Guid || reference.Name != ((TypeRef)target).Name)
                        throw Difference(path);
                    break;
                case CString text:
                    if (text.IsNull() != ((CString)target).IsNull() || !text.Equals(target))
                        throw Difference(path);
                    break;
                case float number:
                    if (BitConverter.SingleToInt32Bits(number) != BitConverter.SingleToInt32Bits((float)target))
                        throw Difference(path);
                    break;
                case double number:
                    if (BitConverter.DoubleToInt64Bits(number) != BitConverter.DoubleToInt64Bits((double)target))
                        throw Difference(path);
                    break;
                default:
                    if (!source.GetType().IsEnum && source.GetType().IsDefined(typeof(EbxClassMetaAttribute)))
                        CompareFields(source, target, path);
                    else if (!source.Equals(target))
                        throw Difference(path);
                    break;
            }
        }

        private static InvalidDataException Difference(string path) =>
            new InvalidDataException($"The .fbproject codec cannot preserve '{path}'.");
    }
}
