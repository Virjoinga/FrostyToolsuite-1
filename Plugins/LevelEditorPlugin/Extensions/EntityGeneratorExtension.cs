using LevelEditorPlugin.Library;
using Frosty.Core;
using LevelEditorPlugin.Controls;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using FrostySdk.Attributes;

namespace LevelEditorPlugin.Extensions
{
    public class EntityGeneratorExtension : MenuExtension
    {
        public override string TopLevelMenuName => "Developer";
        public override string MenuItemName => "Generate Entity Boilerplate Code";
        public override RelayCommand MenuItemClicked => new RelayCommand((o) =>
        {
            string outPath = "Source\\Classes\\" + FrostySdk.ProfilesLibrary.ProfileName;

            List<Type> types = FrostySdk.TypeLibrary.GetConcreteTypes().Where(t => t.IsSubclassOf(EbxHelper.GetType("EntityData"))).ToList();
            while (types.Count > 0)
            {
                Type type = types[0];
                RecursivelyCreateEntityBoilerplate(type, types, outPath);
            }

            types = FrostySdk.TypeLibrary.GetConcreteTypes().Where(t => t.IsSubclassOf(EbxHelper.GetType("SpatialEntityData"))).ToList();
            while (types.Count > 0)
            {
                Type type = types[0];
                RecursivelyCreateSpatialEntityBoilerplate(type, types, outPath);
            }

            types = FrostySdk.TypeLibrary.GetConcreteTypes().Where(t => t.IsSubclassOf(EbxHelper.GetType("ReferenceObjectData"))).ToList();
            while (types.Count > 0)
            {
                Type type = types[0];
                RecursivelyCreateSpatialReferenceEntityBoilerplate(type, types, outPath);
            }

            types = FrostySdk.TypeLibrary.GetConcreteTypes().Where(t => t.IsSubclassOf(EbxHelper.GetType("BaseShapeData"))).ToList();
            while (types.Count > 0)
            {
                Type type = types[0];
                RecursivelyCreateShapeBoilerplate(type, types, outPath);
            }

            types = FrostySdk.TypeLibrary.GetConcreteTypes().Where(t => t.IsSubclassOf(EbxHelper.GetType("ComponentData"))).ToList();
            while (types.Count > 0)
            {
                Type type = types[0];
                RecursivelyCreateComponentBoilerplate(type, types, outPath);
            }

            types = FrostySdk.TypeLibrary.GetConcreteTypes().Where(t => t.IsSubclassOf(EbxHelper.GetType("TimelineTrackData"))).ToList();
            while (types.Count > 0)
            {
                Type type = types[0];
                RecursivelyCreateTimelineTrackBoilerplate(type, types, outPath);
            }

            App.Logger.Log("Generation complete");
            App.Logger.Log($"Generated entity boilerplate code to {outPath}");
        });

        private void RecursivelyCreateEntityBoilerplate(Type type, List<Type> types, string outPath)
        {
            string entityName = CreateEntityName(type);
            if (type.IsSubclassOf(EbxHelper.GetType("SpatialEntityData")) || type.IsSubclassOf(EbxHelper.GetType("SpatialReferenceObjectData")))
            {
                Type tmpType = type;
                while (tmpType != EbxHelper.GetType("EntityData"))
                {
                    types.Remove(tmpType);
                    tmpType = tmpType.BaseType;
                }

                return;
            }

            if (type.BaseType != EbxHelper.GetType("EntityData"))
            {
                RecursivelyCreateEntityBoilerplate(type.BaseType, types, outPath);
            }

            if (Type.GetType($"LevelEditorPlugin.Entities.{entityName}") != null)
            {
                types.Remove(type);
                return;
            }

            string code = CreateEntityBoilerplate(type);
            EbxClassMetaAttribute attr = type.GetCustomAttribute<FrostySdk.Attributes.EbxClassMetaAttribute>();
            string newPath = outPath + $"/Logic/{attr.Namespace}/{entityName}.cs";

            FileInfo fi = new FileInfo(newPath);
            if (!Directory.Exists(fi.DirectoryName))
            {
                Directory.CreateDirectory(fi.DirectoryName);
            }

            using (TextWriter writer = new StreamWriter(new FileStream(newPath, FileMode.Create)))
            {
                writer.WriteLine(code);
            }

            types.Remove(type);
        }

        private void RecursivelyCreateSpatialEntityBoilerplate(Type type, List<Type> types, string outPath)
        {
            string entityName = CreateEntityName(type);
            if (type.IsSubclassOf(EbxHelper.GetType("SpatialReferenceObjectData")))
            {
                Type tmpType = type;
                while (tmpType != EbxHelper.GetType("SpatialEntityData"))
                {
                    types.Remove(tmpType);
                    tmpType = tmpType.BaseType;
                }

                return;
            }

            if (type.BaseType != EbxHelper.GetType("SpatialEntityData"))
            {
                RecursivelyCreateSpatialEntityBoilerplate(type.BaseType, types, outPath);
            }

            if (Type.GetType($"LevelEditorPlugin.Entities.{entityName}") != null)
            {
                types.Remove(type);
                return;
            }

            string code = CreateSpatialEntityBoilerplate(type);
            EbxClassMetaAttribute attr = type.GetCustomAttribute<FrostySdk.Attributes.EbxClassMetaAttribute>();
            string newPath = outPath + $"/Spatial/{attr.Namespace}/{entityName}.cs";

            FileInfo fi = new FileInfo(newPath);
            if (!Directory.Exists(fi.DirectoryName))
            {
                Directory.CreateDirectory(fi.DirectoryName);
            }

            using (TextWriter writer = new StreamWriter(new FileStream(newPath, FileMode.Create)))
            {
                writer.WriteLine(code);
            }

            types.Remove(type);
        }

        private void RecursivelyCreateSpatialReferenceEntityBoilerplate(Type type, List<Type> types, string outPath)
        {
            string entityName = CreateEntityName(type);
            if (type.BaseType != EbxHelper.GetType("ReferenceObjectData"))
            {
                RecursivelyCreateSpatialReferenceEntityBoilerplate(type.BaseType, types, outPath);
            }

            if (Type.GetType($"LevelEditorPlugin.Entities.{entityName}") != null)
            {
                types.Remove(type);
                return;
            }

            string code = CreateSpatialReferenceEntityBoilerplate(type);
            EbxClassMetaAttribute attr = type.GetCustomAttribute<FrostySdk.Attributes.EbxClassMetaAttribute>();
            string newPath = outPath + $"/Reference/{attr.Namespace}/{entityName}.cs";

            FileInfo fi = new FileInfo(newPath);
            if (!Directory.Exists(fi.DirectoryName))
            {
                Directory.CreateDirectory(fi.DirectoryName);
            }

            using (TextWriter writer = new StreamWriter(new FileStream(newPath, FileMode.Create)))
            {
                writer.WriteLine(code);
            }

            types.Remove(type);
        }

        private void RecursivelyCreateShapeBoilerplate(Type type, List<Type> types, string outPath)
        {
            string entityName = CreateEntityName(type);
            if (type.IsSubclassOf(EbxHelper.GetType("SpatialEntityData")) || type.IsSubclassOf(EbxHelper.GetType("SpatialReferenceObjectData")))
            {
                Type tmpType = type;
                while (tmpType != EbxHelper.GetType("EntityData"))
                {
                    types.Remove(tmpType);
                    tmpType = tmpType.BaseType;
                }

                return;
            }

            if (type.BaseType != EbxHelper.GetType("BaseShapeData"))
            {
                RecursivelyCreateShapeBoilerplate(type.BaseType, types, outPath);
            }

            if (Type.GetType($"LevelEditorPlugin.Entities.{entityName}") != null)
            {
                types.Remove(type);
                return;
            }

            string code = CreateShapeBoilerplate(type);
            EbxClassMetaAttribute attr = type.GetCustomAttribute<FrostySdk.Attributes.EbxClassMetaAttribute>();
            string newPath = outPath + $"/Shapes/{attr.Namespace}/{entityName}.cs";

            FileInfo fi = new FileInfo(newPath);
            if (!Directory.Exists(fi.DirectoryName))
            {
                Directory.CreateDirectory(fi.DirectoryName);
            }

            using (TextWriter writer = new StreamWriter(new FileStream(newPath, FileMode.Create)))
            {
                writer.WriteLine(code);
            }

            types.Remove(type);
        }

        private void RecursivelyCreateComponentBoilerplate(Type type, List<Type> types, string outPath)
        {
            string entityName = CreateEntityName(type);
            if (type.IsSubclassOf(EbxHelper.GetType("SpatialEntityData")) || type.IsSubclassOf(EbxHelper.GetType("SpatialReferenceObjectData")))
            {
                Type tmpType = type;
                while (tmpType != EbxHelper.GetType("EntityData"))
                {
                    types.Remove(tmpType);
                    tmpType = tmpType.BaseType;
                }

                return;
            }

            if (type.BaseType != EbxHelper.GetType("ComponentData"))
            {
                RecursivelyCreateComponentBoilerplate(type.BaseType, types, outPath);
            }

            if (Type.GetType($"LevelEditorPlugin.Entities.{entityName}") != null)
            {
                types.Remove(type);
                return;
            }

            string code = CreateComponentBoilerplate(type);
            EbxClassMetaAttribute attr = type.GetCustomAttribute<FrostySdk.Attributes.EbxClassMetaAttribute>();
            string newPath = outPath + $"/Components/{attr.Namespace}/{entityName}.cs";

            FileInfo fi = new FileInfo(newPath);
            if (!Directory.Exists(fi.DirectoryName))
            {
                Directory.CreateDirectory(fi.DirectoryName);
            }

            using (TextWriter writer = new StreamWriter(new FileStream(newPath, FileMode.Create)))
            {
                writer.WriteLine(code);
            }

            types.Remove(type);
        }

        private void RecursivelyCreateTimelineTrackBoilerplate(Type type, List<Type> types, string outPath)
        {
            string entityName = CreateEntityName(type);
            if (type.IsSubclassOf(EbxHelper.GetType("SpatialEntityData")) || type.IsSubclassOf(EbxHelper.GetType("SpatialReferenceObjectData")))
            {
                Type tmpType = type;
                while (tmpType != EbxHelper.GetType("EntityData"))
                {
                    types.Remove(tmpType);
                    tmpType = tmpType.BaseType;
                }

                return;
            }

            if (type.BaseType != EbxHelper.GetType("TimelineTrackData"))
            {
                RecursivelyCreateTimelineTrackBoilerplate(type.BaseType, types, outPath);
            }

            if (Type.GetType($"LevelEditorPlugin.Entities.{entityName}") != null)
            {
                types.Remove(type);
                return;
            }

            string code = CreateTimelineTrackBoilerplate(type);
            EbxClassMetaAttribute attr = type.GetCustomAttribute<FrostySdk.Attributes.EbxClassMetaAttribute>();
            string newPath = outPath + $"/Tracks/{attr.Namespace}/{entityName}.cs";

            FileInfo fi = new FileInfo(newPath);
            if (!Directory.Exists(fi.DirectoryName))
            {
                Directory.CreateDirectory(fi.DirectoryName);
            }

            using (TextWriter writer = new StreamWriter(new FileStream(newPath, FileMode.Create)))
            {
                writer.WriteLine(code);
            }

            types.Remove(type);
        }

        private string CreateEntityBoilerplate(Type entityType)
        {
            StringBuilder sb = new StringBuilder();

            string entityName = CreateEntityName(entityType);
            string parentEntity = (entityType.BaseType != EbxHelper.GetType("EntityData")) ? CreateEntityName(entityType.BaseType) : "LogicEntity";

            PropertyInfo pi = entityType.GetProperty("Realm");

            sb.AppendLine("using System.Collections.Generic;");
            sb.AppendLine("using LevelEditorPlugin.Library;");
            sb.AppendLine();

            sb.AppendLine($"namespace {EntityNamespace}");
            sb.AppendLine("{");

            sb.AppendLine($"\t[EntityBinding(DataType = \"{entityType.Name}\")]");
            sb.AppendLine($"\tpublic class {entityName} : {parentEntity}");
            sb.AppendLine("\t{");
            sb.AppendLine($"\t\tpublic new dynamic Data => data;");
            sb.AppendLine($"\t\tpublic override string DisplayName => \"{CreateDisplayName(entityType.Name)}\";");
            if (pi != null && pi.PropertyType == EbxHelper.GetType("Realm"))
            {
                sb.AppendLine($"\t\tpublic override dynamic Realm => Data.Realm;");
            }
            sb.AppendLine();
            sb.AppendLine($"\t\tpublic {entityName}(dynamic inData, Entity inParent)");
            sb.AppendLine("\t\t\t: base((object)inData, inParent)");
            sb.AppendLine("\t\t{");
            sb.AppendLine("\t\t}");
            sb.AppendLine("\t}");
            sb.AppendLine("}");

            return sb.ToString();
        }

        private string CreateSpatialEntityBoilerplate(Type entityType)
        {
            StringBuilder sb = new StringBuilder();

            string entityName = CreateEntityName(entityType);
            string parentEntity = (entityType.BaseType != EbxHelper.GetType("SpatialEntityData")) ? CreateEntityName(entityType.BaseType) : "SpatialEntity";

            PropertyInfo pi = entityType.GetProperty("Realm");

            sb.AppendLine("using System.Collections.Generic;");
            sb.AppendLine("using LevelEditorPlugin.Library;");
            sb.AppendLine();

            sb.AppendLine($"namespace {EntityNamespace}");
            sb.AppendLine("{");

            sb.AppendLine($"\t[EntityBinding(DataType = \"{entityType.Name}\")]");
            sb.AppendLine($"\tpublic class {entityName} : {parentEntity}");
            sb.AppendLine("\t{");
            sb.AppendLine($"\t\tpublic new dynamic Data => data;");
            if (pi != null && pi.PropertyType == EbxHelper.GetType("Realm"))
            {
                sb.AppendLine($"\t\tpublic override dynamic Realm => Data.Realm;");
            }
            sb.AppendLine();
            sb.AppendLine($"\t\tpublic {entityName}(dynamic inData, Entity inParent)");
            sb.AppendLine("\t\t\t: base((object)inData, inParent)");
            sb.AppendLine("\t\t{");
            sb.AppendLine("\t\t}");
            sb.AppendLine("\t}");
            sb.AppendLine("}");

            return sb.ToString();
        }

        private string CreateSpatialReferenceEntityBoilerplate(Type entityType)
        {
            StringBuilder sb = new StringBuilder();

            string entityName = CreateEntityName(entityType);
            string parentEntity = (entityType.BaseType != EbxHelper.GetType("ReferenceObjectData")) ? CreateEntityName(entityType.BaseType) : "ReferenceObject";

            PropertyInfo pi = entityType.GetProperty("Realm");

            sb.AppendLine("using System.Collections.Generic;");
            sb.AppendLine("using LevelEditorPlugin.Library;");
            sb.AppendLine();

            sb.AppendLine($"namespace {EntityNamespace}");
            sb.AppendLine("{");

            sb.AppendLine($"\t[EntityBinding(DataType = \"{entityType.Name}\")]");
            sb.AppendLine($"\tpublic class {entityName} : {parentEntity}");
            sb.AppendLine("\t{");
            sb.AppendLine($"\t\tpublic new dynamic Data => data;");
            if (pi != null && pi.PropertyType == EbxHelper.GetType("Realm"))
            {
                sb.AppendLine($"\t\tpublic override dynamic Realm => Data.Realm;");
            }
            sb.AppendLine();
            sb.AppendLine($"\t\tpublic {entityName}(dynamic inData, Entity inParent)");
            sb.AppendLine("\t\t\t: base((object)inData, inParent)");
            sb.AppendLine("\t\t{");
            sb.AppendLine("\t\t}");
            sb.AppendLine("\t}");
            sb.AppendLine("}");

            return sb.ToString();
        }

        private string CreateShapeBoilerplate(Type shapeType)
        {
            StringBuilder sb = new StringBuilder();

            string entityName = CreateEntityName(shapeType);
            string parentEntity = (shapeType.BaseType != EbxHelper.GetType("BaseShapeData")) ? CreateEntityName(shapeType.BaseType) : "BaseShape";

            sb.AppendLine("using Frosty.Core.Viewport;");
            sb.AppendLine("using System.Numerics;");
            sb.AppendLine("using LevelEditorPlugin.Library;");
            sb.AppendLine();

            sb.AppendLine($"namespace {EntityNamespace}");
            sb.AppendLine("{");

            sb.AppendLine($"\t[EntityBinding(DataType = \"{shapeType.Name}\")]");
            sb.AppendLine($"\tpublic class {entityName} : {parentEntity}");
            sb.AppendLine("\t{");
            sb.AppendLine($"\t\tpublic new dynamic Data => data;");
            sb.AppendLine($"\t\tpublic override string DisplayName => \"{CreateDisplayName(shapeType.Name)}\";");
            sb.AppendLine();
            sb.AppendLine($"\t\tpublic {entityName}(dynamic inData, Entity inParent)");
            sb.AppendLine("\t\t\t: base((object)inData, inParent)");
            sb.AppendLine("\t\t{");
            sb.AppendLine("\t\t}");
            if (parentEntity == "ShapeEntity")
            {
                sb.AppendLine();
                sb.AppendLine($"\t\tpublic override Matrix4x4 GetLocalTransform()");
                sb.AppendLine("\t\t{");
                sb.AppendLine("\t\t\treturn Matrix4x4.Identity; // @todo: Implement actual object transform");
                sb.AppendLine("\t\t}");
                sb.AppendLine();
                sb.AppendLine($"\t\tpublic override Matrix4x4 GetTransform()");
                sb.AppendLine("\t\t{");
                sb.AppendLine("\t\t\treturn Matrix4x4.Identity; // @todo: Implement actual object transform");
                sb.AppendLine("\t\t}");
                sb.AppendLine();
                sb.AppendLine($"\t\tpublic override void SetTransform(Matrix4x4 m, bool suppressUpdate)");
                sb.AppendLine("\t\t{");
                sb.AppendLine("\t\t\t//@todo");
                sb.AppendLine("\t\t}");
            }
            sb.AppendLine("\t}");
            sb.AppendLine("}");

            return sb.ToString();
        }

        private string CreateComponentBoilerplate(Type componentType)
        {
            StringBuilder sb = new StringBuilder();

            string entityName = CreateEntityName(componentType);
            string parentEntity = (componentType.BaseType != EbxHelper.GetType("ComponentData")) ? CreateEntityName(componentType.BaseType) : "Component";

            sb.AppendLine();

            sb.AppendLine($"namespace {EntityNamespace}");
            sb.AppendLine("{");

            sb.AppendLine($"\t[EntityBinding(DataType = \"{componentType.Name}\")]");
            sb.AppendLine($"\tpublic class {entityName} : {parentEntity}");
            sb.AppendLine("\t{");
            sb.AppendLine($"\t\tpublic new dynamic Data => data;");
            sb.AppendLine($"\t\tpublic override string DisplayName => \"{CreateDisplayName(componentType.Name)}\";");
            sb.AppendLine();
            sb.AppendLine($"\t\tpublic {entityName}(dynamic inData, Entity inParent)");
            sb.AppendLine("\t\t\t: base((object)inData, inParent)");
            sb.AppendLine("\t\t{");
            sb.AppendLine("\t\t}");
            sb.AppendLine("\t}");
            sb.AppendLine("}");

            return sb.ToString();
        }

        private string CreateTimelineTrackBoilerplate(Type componentType)
        {
            StringBuilder sb = new StringBuilder();

            string entityName = CreateEntityName(componentType);
            string parentEntity = (componentType.BaseType != EbxHelper.GetType("TimelineTrackData")) ? CreateEntityName(componentType.BaseType) : "TimelineTrack";

            sb.AppendLine();

            sb.AppendLine($"namespace {EntityNamespace}");
            sb.AppendLine("{");

            sb.AppendLine($"\t[EntityBinding(DataType = \"{componentType.Name}\")]");
            sb.AppendLine($"\tpublic class {entityName} : {parentEntity}");
            sb.AppendLine("\t{");
            sb.AppendLine($"\t\tpublic new dynamic Data => data;");
            sb.AppendLine($"\t\tpublic override string DisplayName => \"{CreateDisplayName(componentType.Name)}\";");
            sb.AppendLine();
            sb.AppendLine($"\t\tpublic {entityName}(dynamic inData, Entity inParent)");
            sb.AppendLine("\t\t\t: base((object)inData, inParent)");
            sb.AppendLine("\t\t{");
            sb.AppendLine("\t\t}");
            sb.AppendLine("\t}");
            sb.AppendLine("}");

            return sb.ToString();
        }

        private static string EntityNamespace => GameProfile.IsGW1 ? "LevelEditorPlugin.Entities.GW1" : GameProfile.IsGW2 ? "LevelEditorPlugin.Entities.GW2" : "LevelEditorPlugin.Entities";

        private string CreateEntityName(Type type)
        {
            string entityName = type.Name;
            if (entityName.EndsWith("Data")) entityName = entityName.Remove(entityName.Length - 4);
            return entityName;
        }

        private string CreateDisplayName(string name)
        {
            if (name.EndsWith("EntityData")) name = name.Remove(name.Length - 10);
            else if (name.EndsWith("ObjectData")) name = name.Remove(name.Length - 10);
            else if (name.EndsWith("Data")) name = name.Remove(name.Length - 4);
            return name;
        }
    }
}
