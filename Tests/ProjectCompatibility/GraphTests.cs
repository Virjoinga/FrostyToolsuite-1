using FrostySdk;
using FrostySdk.Ebx;
using FrostySdk.IO;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;

namespace Frosty.Core.Projects
{
    // The test runner initializes the fork's BFN SDK. All data is synthetic.
    internal static class GraphTests
    {
        public static void Run()
        {
            Check(ProfilesLibrary.ProfileName == "PVZBattleforNeighborville", "Expected BFN SDK.");
            RoundTripSkeleton();
            XmlExport();
            References();
            DuplicateIndices();
            BoxedValues();
            RejectInvalidDocuments();
        }

        public static void RunPvz1()
        {
            Check(ProfilesLibrary.ProfileName == "PVZ.Main_Win64_Retail", "Expected PVZ1 SDK.");
            dynamic root = TypeLibrary.CreateObject("BattlepackPoolList");
            dynamic child = TypeLibrary.CreateObject("BattlepackPool");
            root.Name = new CString("refs");
            child.Name = new CString("nested");
            child.Key = new CString("one");
            child.Label = new CString("two");
            child.Description = new CString("three");
            var graph = new EbxAsset((object)root);
            // The binary writer can legitimately compact a sparse local ID to index 1.
            child.SetInstanceGuid(new AssetClassGuid(416));
            graph.AddObject(child);
            Guid file = Guid.NewGuid(), instance = Guid.NewGuid();
            graph.AddDependency(file);
            var pointers = (List<PointerRef>)root.Pools;
            pointers.Add(new PointerRef((object)child));
            pointers.Add(new PointerRef((object)child));
            pointers.Add(new PointerRef());
            pointers.Add(new PointerRef(new EbxImportReference { FileGuid = file, ClassGuid = instance }));
            var state = new ProjectState
            {
                Profile = ProfilesLibrary.ProfileName,
                Assets = { new ProjectAsset { Kind = "ebx", Name = "refs", Id = graph.FileGuid, Added = true, Graph = graph } }
            };

            var dir = Directory.CreateTempSubdirectory("pvz-pointers-");
            try
            {
                string source = Path.Combine(dir.FullName, "source.fbproject");
                string manifest = Path.Combine(dir.FullName, "folder", "project.yaml");
                string target = Path.Combine(dir.FullName, "target.fbproject");
                var single = new SingleFileProjectStorage(strictConversion: true);
                var folder = new FolderProjectStorage();
                single.Write(source, state, true);
                var binary = single.Read(source);
                byte[] expected = ProjectEbxYaml.Write(binary.Assets.Single().Graph);
                folder.Write(manifest, binary, true);
                var restored = folder.Read(manifest);
                var loaded = restored.Assets.Single().Graph;
                Check(ProjectEbxYaml.Write(loaded).SequenceEqual(expected), "Binary-originated EBX graph changed in folder.");
                dynamic nested = loaded.Objects.Last();
                var actual = (List<PointerRef>)((dynamic)loaded.RootObject).Pools;
                Check(loaded.FileGuid == graph.FileGuid && loaded.RootInstanceGuid == graph.RootInstanceGuid &&
                    loaded.Objects.Count() == 2 && nested.GetInstanceGuid().InternalId == 1 &&
                    EbxGraphAccess.GetReferenceCount(loaded, 1) == 2 && (string)nested.Label == "two" &&
                    actual.Count == 4 && ReferenceEquals(actual[0].Internal, nested) && ReferenceEquals(actual[1].Internal, nested) &&
                    actual[2].Type == PointerRefType.Null && actual[3].External.FileGuid == file &&
                    actual[3].External.ClassGuid == instance && loaded.Dependencies.Single() == file,
                    "PVZ1 shared, null or external pointer changed.");
                single.Write(target, restored, true);
                Check(File.ReadAllBytes(source).SequenceEqual(File.ReadAllBytes(target)),
                    "Binary to folder to binary changed deterministic project bytes.");
                var result = single.Read(target).Assets.Single().Graph;
                Check(expected.SequenceEqual(ProjectEbxYaml.Write(result)), "Final binary graph changed.");

                // Internal renumbering is allowed, but changing shared identity must still fail.
                actual[1] = new PointerRef(loaded.RootObject);
                try { BinaryGraphVerifier.Verify(loaded, result); }
                catch (InvalidDataException) { return; }
                throw new InvalidOperationException("Accepted an internal pointer to the wrong object.");
            }
            finally { dir.Delete(true); }
        }

        public static void Sweep()
        {
            var sdk = TypeLibrary.GetType("DataContainer").Assembly;
            int count = 0;
            foreach (Type type in sdk.GetExportedTypes())
            {
                if (type.IsAbstract || type.GetMethod("GetInstanceGuid") == null)
                    continue;
                try
                {
                    var graph = new EbxAsset(Activator.CreateInstance(type));
                    byte[] bytes = ProjectEbxYaml.Write(graph);
                    EbxAsset restored = ProjectEbxYaml.Read(bytes);
                    Check(restored.RootObject.GetType() == type && bytes.SequenceEqual(ProjectEbxYaml.Write(restored)),
                        $"Noncanonical round trip of {type.Name}.");
                    count++;
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException($"Failed SDK sweep for {type.Name}.", ex);
                }
            }
            Check(count > 0, "No concrete SDK classes found.");
            Console.WriteLine($"{ProfilesLibrary.ProfileName}: {count} synthetic default graphs round-tripped.");
        }

        private static void XmlExport()
        {
            static byte[] Export(EbxAsset graph)
            {
                using var stream = new MemoryStream();
                using (var writer = new EbxXmlWriter(graph, stream, null, 4, false))
                    writer.WriteObjects();
                return stream.ToArray();
            }
            dynamic skeleton = TypeLibrary.CreateObject("SkeletonAsset");
            skeleton.Name = new CString("Gameplay/Example");
            skeleton.BoneNames.Add(new CString("root"));
            var asset = new EbxAsset((object)skeleton);
            byte[] baseline = Export(asset);
            XDocument xml = XDocument.Load(new MemoryStream(baseline));
            Check((string)xml.Root.Attribute("Guid") == asset.FileGuid.ToString()
                && xml.Root.Element("SkeletonAsset")?.Element("BoneNames")?.Element("member")?.Value == "root",
                "Unexpected XML skeleton export.");
            Check(Export(ProjectEbxYaml.Read(ProjectEbxYaml.Write(asset))).SequenceEqual(baseline),
                "XML export changed after EBX graph round trip.");
        }

        private static void RoundTripSkeleton()
        {
            dynamic skeleton = TypeLibrary.CreateObject("SkeletonAsset");
            skeleton.Name = new CString("Gameplay/Example");
            skeleton.__Id = new CString("explicit title");
            var names = (List<CString>)skeleton.BoneNames;
            names.AddRange([new CString("on"), new CString("001"), new CString("~"), new CString(""),
                default, new CString("  \t# :\r\nnull\\\"é🤖"), new CString("a\0b")]);
            var hierarchy = (List<int>)skeleton.Hierarchy;
            hierarchy.AddRange(Enumerable.Range(-50_000, 100_000));
            dynamic transform = TypeLibrary.CreateObject("LinearTransform");
            transform.right.x = BitConverter.Int32BitsToSingle(int.MinValue);
            transform.right.y = float.MaxValue;
            transform.right.z = BitConverter.Int32BitsToSingle(unchecked((int)0xffc00123));
            skeleton.LocalPose.Add(transform);
            var asset = new EbxAsset((object)skeleton) { TransientEdit = true };

            var watch = Stopwatch.StartNew();
            byte[] bytes = ProjectEbxYaml.Write(asset);
            long writeMs = watch.ElapsedMilliseconds;
            watch.Restart();
            EbxAsset loaded = ProjectEbxYaml.Read(bytes);
            long readMs = watch.ElapsedMilliseconds;
            Console.WriteLine($"EBX YAML 100,000 Int32 values: {bytes.Length} bytes, write {writeMs} ms, read {readMs} ms");
            dynamic copy = loaded.RootObject;
            Check(loaded.TransientEdit && loaded.FileGuid == asset.FileGuid && loaded.RootInstanceGuid == asset.RootInstanceGuid,
                "File or root identity changed.");
            Check(((List<int>)copy.Hierarchy).SequenceEqual(hierarchy), "Large array changed.");
            Check((string)copy.__Id == "explicit title", "Transient title changed.");
            var actual = (List<CString>)copy.BoneNames;
            Check(names.Count == actual.Count && names.Select(s => s.ToString()).SequenceEqual(actual.Select(s => s.ToString())),
                "Null, empty, Unicode or ambiguous CString changed.");
            Check(BitConverter.SingleToInt32Bits((float)copy.LocalPose[0].right.x) == int.MinValue &&
                BitConverter.SingleToInt32Bits((float)copy.LocalPose[0].right.z) == unchecked((int)0xffc00123) &&
                (float)copy.LocalPose[0].right.y == float.MaxValue, "Nested Float32 changed.");
            string yaml = Encoding.UTF8.GetString(bytes);
            Check(yaml.StartsWith("schema: 1\n", StringComparison.Ordinal) && !yaml.Contains('\r') && yaml.EndsWith('\n'),
                "Expected UTF-8 without BOM and LF ending.");
            Check(ProjectEbxYaml.Write(loaded).SequenceEqual(bytes), "Non-deterministic EBX rewrite.");

            // Make a real external edit, retaining every other array element.
            string edited = yaml.Replace("- \"001\"", "- \"external\"");
            dynamic reloaded = ProjectEbxYaml.Read(Encoding.UTF8.GetBytes(edited)).RootObject;
            Check((string)reloaded.BoneNames[1] == "external", "External string edit ignored.");
        }

        private static void References()
        {
            dynamic a = TypeLibrary.CreateObject("Achievement");
            dynamic b = TypeLibrary.CreateObject("Achievement");
            dynamic c = TypeLibrary.CreateObject("Achievement");
            var asset = new EbxAsset((object)a, (object)c);
            b.SetInstanceGuid(new AssetClassGuid(42));
            asset.AddObject(b);
            a.PS4Data = new PointerRef((object)b);
            a.XboxOneData = new PointerRef((object)b);
            b.PS4Data = new PointerRef((object)a);
            Guid file = Guid.NewGuid(), instance = Guid.NewGuid();
            b.OriginData = new PointerRef(new EbxImportReference { FileGuid = file, ClassGuid = instance });
            asset.AddDependency(file);
            asset.AddDependency(Guid.NewGuid());
            byte[] bytes = ProjectEbxYaml.Write(asset);
            EbxAsset loaded = ProjectEbxYaml.Read(bytes);
            var nodes = loaded.Objects.ToArray();
            dynamic first = nodes[0];
            dynamic third = nodes[2];
            Check(nodes.Length == 3 && loaded.RootObjects.SequenceEqual(nodes.Take(2)) &&
                loaded.ExportedObjects.SequenceEqual(nodes.Take(2)), "Root or exported order changed.");
            Check(ReferenceEquals(first.PS4Data.Internal, nodes[2]) && ReferenceEquals(first.XboxOneData.Internal, nodes[2])
                && ReferenceEquals(third.PS4Data.Internal, nodes[0]), "Shared or circular identity changed.");
            Check(third.GetInstanceGuid().InternalId == 42 && first.OriginData.Type == PointerRefType.Null,
                "Internal identity or null pointer changed.");
            Check(third.OriginData.External.FileGuid == file && third.OriginData.External.ClassGuid == instance &&
                asset.Dependencies.SequenceEqual(loaded.Dependencies), "External reference or dependencies changed.");
            string yaml = Encoding.UTF8.GetString(bytes);
            Reject(yaml.Replace("ref: \"i:42\"", "ref: \"i:999\""));
            Guid replacement = Guid.NewGuid();
            Reject(yaml.Replace($"file: \"{file}\"", $"file: \"{replacement}\""));
            EbxAsset edited = ProjectEbxYaml.Read(Encoding.UTF8.GetBytes(yaml.Replace(file.ToString(), replacement.ToString())));
            Check(edited.Dependencies.First() == replacement && ((dynamic)edited.Objects.Last()).OriginData.External.FileGuid == replacement,
                "Consistent external dependency edit was lost.");
            b.OriginData = new PointerRef(replacement);
            byte[] untracked = ProjectEbxYaml.Write(asset);
            Check(ProjectEbxYaml.Read(untracked).Dependencies.SequenceEqual(asset.Dependencies) &&
                Encoding.UTF8.GetString(untracked).Contains("untracked"), "Untracked external pointer changed dependencies.");
            a.PS4Data = new PointerRef(new object());
            try { ProjectEbxYaml.Write(asset); }
            catch (InvalidDataException) { return; }
            throw new InvalidOperationException("Accepted dangling internal pointer.");
        }

        private static void DuplicateIndices()
        {
            dynamic root = TypeLibrary.CreateObject("Achievement");
            var asset = new EbxAsset((object)root);
            foreach (string property in new[] { "PS4Data", "XboxOneData" })
            {
                dynamic child = TypeLibrary.CreateObject("Achievement");
                child.SetInstanceGuid(new AssetClassGuid(7));
                asset.AddObject(child);
                ((object)root).GetType().GetProperty(property).SetValue(root, new PointerRef((object)child));
            }
            byte[] bytes = ProjectEbxYaml.Write(asset);
            var loaded = ProjectEbxYaml.Read(bytes);
            dynamic first = loaded.RootObject;
            Check(!ReferenceEquals(first.PS4Data.Internal, first.XboxOneData.Internal) &&
                loaded.Objects.ElementAt(1) == first.PS4Data.Internal && loaded.Objects.Last() == first.XboxOneData.Internal &&
                bytes.SequenceEqual(ProjectEbxYaml.Write(loaded)), "Duplicate internal indices collapsed.");
            string yaml = Encoding.UTF8.GetString(bytes);
            Reject(yaml.Replace("i:7:2", "i:7"));
            Reject(yaml.Replace("i:7:2", "e:" + asset.RootInstanceGuid));
            Reject(yaml.Replace("refs: 1", "refs: -1"));
        }

        private static void BoxedValues()
        {
            var original = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");
                foreach (BoxedValueRef box in new BoxedValueRef[]
                {
                    new(), new(true, EbxFieldType.Boolean),
                    new(ulong.MaxValue, EbxFieldType.UInt64), new(long.MinValue, EbxFieldType.Int64),
                    new(uint.MaxValue, EbxFieldType.UInt32), new(int.MinValue, EbxFieldType.Int32),
                    new(ushort.MaxValue, EbxFieldType.UInt16), new(short.MinValue, EbxFieldType.Int16),
                    new(byte.MaxValue, EbxFieldType.UInt8), new(sbyte.MinValue, EbxFieldType.Int8),
                    new(double.Pi, EbxFieldType.Float64), new(double.NegativeInfinity, EbxFieldType.Float64),
                    new(BitConverter.Int64BitsToDouble(0x7ff8000000000001L), EbxFieldType.Float64),
                    new(Guid.NewGuid(), EbxFieldType.Guid),
                    new(new Sha1(Enumerable.Range(1, 20).Select(i => (byte)i).ToArray()), EbxFieldType.Sha1),
                    new(new ResourceRef(ulong.MaxValue), EbxFieldType.ResourceRef),
                    new(new CString("false"), EbxFieldType.CString), new(new FileRef("a/b"), EbxFieldType.FileRef),
                    new(new TypeRef(), EbxFieldType.TypeRef), new(new TypeRef("Float32"), EbxFieldType.TypeRef),
                    new(new TypeRef(Guid.NewGuid()), EbxFieldType.TypeRef),
                    new(new TypeRef("Float32"), EbxFieldType.Delegate),
                    new(new List<int> { 0, 1, -1 }, EbxFieldType.Array, EbxFieldType.Int32, EbxFieldCategory.ArrayType),
                    new(new List<uint>(), EbxFieldType.UInt32, EbxFieldType.UInt32, EbxFieldCategory.ArrayType),
                    new(null, EbxFieldType.UInt32, EbxFieldType.UInt32, EbxFieldCategory.ArrayType),
                    new(new List<List<int>> { new() { 1, 2, 3 }, new() }, EbxFieldType.Array, EbxFieldType.Array, EbxFieldCategory.ArrayType),
                    new(TypeLibrary.CreateObject("Vec3"), EbxFieldType.Struct),
                    new(Enum.ToObject(TypeLibrary.GetType("FieldAccessType"), -1), EbxFieldType.Enum)
                })
                {
                    dynamic node = TypeLibrary.CreateObject("TypeInfoFieldStructValue");
                    node.Value = box;
                    var asset = new EbxAsset((object)node);
                    byte[] bytes = ProjectEbxYaml.Write(asset);
                    var result = ProjectEbxYaml.Read(bytes);
                    BoxedValueRef actual = ((dynamic)result.RootObject).Value;
                    Check(actual.Type == box.Type && actual.ArrayType == box.ArrayType &&
                        actual.Category == box.Category && actual.Value?.GetType() == box.Value?.GetType(),
                        $"Boxed metadata changed for {box.Type}.");
                    if (actual.Value is TypeRef t)
                        Check(t.Guid == ((TypeRef)box.Value).Guid && t.Name == ((TypeRef)box.Value).Name,
                            "TypeRef representation changed.");
                    else if (actual.Value is double d)
                        Check(BitConverter.DoubleToInt64Bits(d) == BitConverter.DoubleToInt64Bits((double)box.Value),
                            "Float64 bits changed.");
                    else if (actual.Value is List<List<int>> nested)
                        Check(nested.Count == 2 && nested[0].SequenceEqual([1, 2, 3]) && nested[1].Count == 0,
                            "Nested array changed.");
                    else if (actual.Value is IList list)
                        Check(list.Cast<object>().SequenceEqual(((IList)box.Value).Cast<object>()), "Boxed array changed.");
                    else
                        Check(Equals(box.Value, actual.Value), $"Boxed {box.Type} changed.");
                    Check(bytes.SequenceEqual(ProjectEbxYaml.Write(result)), $"Noncanonical box {box.Type}.");
                }
            }
            finally { CultureInfo.CurrentCulture = original; }
        }

        private static void RejectInvalidDocuments()
        {
            var asset = new EbxAsset((object)TypeLibrary.CreateObject("SkeletonAsset"));
            string yaml = Encoding.UTF8.GetString(ProjectEbxYaml.Write(asset));
            Reject(yaml.Replace("schema: 1", "schema: 2"));
            Reject(yaml.Replace("schema: 1", "schema: 1\nschema: 1"));
            Reject(yaml.Replace("schema: 1", "schema: !!int 1"));
            Reject(yaml.Replace("schema: 1", "schema: &x 1"));
            Reject(yaml.Replace("schema: 1", "schema: *x"));
            Reject(yaml.Replace("SkeletonAsset", "System.IO.FileInfo, System.Private.CoreLib"));
            Reject(yaml.Replace("SkeletonAsset", "UnknownAssetType"));
            Reject(yaml.Replace("BoneNames", "MissingNames"));
            Reject(yaml.Replace("LocalPose\": []", "LocalPose\": [null]"));
            Reject(yaml.Replace("Hierarchy\": []", "Hierarchy\": null"));
            Reject(yaml.Replace("Hierarchy\": []", "Hierarchy\": [2147483648]"));
            Reject(yaml.Replace("BoneNames\": []", "BoneNames\": [on]"));
            Reject(yaml + "---\nmore: 1\n");
            Reject(new string('[', 200) + new string(']', 200));
            dynamic node = TypeLibrary.CreateObject("TypeInfoFieldStructValue");
            node.Value = new BoxedValueRef(1, EbxFieldType.Int32);
            string box = Encoding.UTF8.GetString(ProjectEbxYaml.Write(new EbxAsset((object)node)));
            Reject(box.Replace("type: \"Int32\"", "type: \"System.Int32\""));
            Reject(box.Replace("type: \"Int32\"", "type: \"Array:Int32\""));
            Reject(box.Replace("kind: \"Int32\"", "kind: \"UInt32\""));
        }

        private static void Reject(string yaml)
        {
            try { ProjectEbxYaml.Read(Encoding.UTF8.GetBytes(yaml)); }
            catch (InvalidDataException) { return; }
            throw new InvalidOperationException("Malformed EBX YAML accepted: " + yaml[..Math.Min(yaml.Length, 400)]);
        }

        private static void Check(bool condition, string message)
        {
            if (!condition)
                throw new InvalidOperationException(message);
        }
    }
}
