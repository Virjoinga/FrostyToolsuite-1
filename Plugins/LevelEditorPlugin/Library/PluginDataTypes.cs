using FrostySdk.Attributes;
using FrostySdk.IO;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;

namespace LevelEditorPlugin.Library
{
    public static class PluginDataTypes
    {
        private class PropertyDef
        {
            public string Name;
            public Type Type;
            public CustomAttributeBuilder[] Attributes;
        }

        private static readonly Dictionary<string, Type> types = new Dictionary<string, Type>();
        private static readonly object typesLock = new object();

        public static Type StaticModelGroupElementEntityData => GetOrBuild("StaticModelGroupElementEntityData", "EntityData", () =>
        {
            var props = new List<PropertyDef>
            {
                Prop("Blueprint", typeof(FrostySdk.Ebx.PointerRef), FieldMeta(EbxFieldType.Pointer, "ObjectBlueprint")),
                Prop("InternalBlueprint", typeof(FrostySdk.Ebx.PointerRef), Hidden()),
                Prop("Transform", EbxHelper.GetType("LinearTransform"), FieldMeta(EbxFieldType.Struct)),
                Prop("ObjectVariation", typeof(FrostySdk.Ebx.PointerRef), FieldMeta(EbxFieldType.Pointer, "Asset")),
                Prop("ObjectVariationHash", typeof(uint)),
            };
            Type renderingOverrides = EbxHelper.GetType("RenderingOverrides");
            if (renderingOverrides != null)
            {
                props.Add(Prop("RenderingOverrides", renderingOverrides, FieldMeta(EbxFieldType.Struct)));
            }
            props.Add(Prop("RadiosityTypeOverride", EbxHelper.GetType("RadiosityTypeOverride")));
            props.Add(Prop("TerrainShaderNodesEnable", typeof(bool)));
            props.Add(Prop("HavokShapeType", typeof(FrostySdk.Ebx.CString)));
            props.Add(Prop("Index", typeof(int), Hidden()));
            props.Add(Prop("IsHavok", typeof(bool), Hidden()));
            return props;
        });

        public static Type WorldReferenceObjectData => GetOrBuild("WorldReferenceObjectData", "SubWorldReferenceObjectData", () => new List<PropertyDef>
        {
            Prop("WorldData", EbxHelper.GetType("WorldData"), Hidden()),
            Prop("EbxAsset", typeof(EbxAsset), Hidden()),
        });

        public static dynamic CreateStaticModelGroupElementEntityData()
        {
            dynamic obj = Activator.CreateInstance(StaticModelGroupElementEntityData);
            obj.Transform = EbxHelper.Create("LinearTransform");
            if (EbxHelper.GetType("RenderingOverrides") != null)
            {
                obj.RenderingOverrides = EbxHelper.Create("RenderingOverrides");
            }
            return obj;
        }

        public static dynamic CreateWorldReferenceObjectData()
        {
            return Activator.CreateInstance(WorldReferenceObjectData);
        }

        public static bool IsStaticModelGroupElementEntityData(object obj)
        {
            return obj != null && StaticModelGroupElementEntityData.IsInstanceOfType(obj);
        }

        private static PropertyDef Prop(string name, Type type, params CustomAttributeBuilder[] attributes)
        {
            return new PropertyDef() { Name = name, Type = type ?? typeof(object), Attributes = attributes };
        }

        private static CustomAttributeBuilder Hidden()
        {
            return new CustomAttributeBuilder(typeof(IsHiddenAttribute).GetConstructor(Type.EmptyTypes), new object[0]);
        }

        private static CustomAttributeBuilder FieldMeta(EbxFieldType type, string baseType = "")
        {
            ConstructorInfo ctor = typeof(EbxFieldMetaAttribute).GetConstructor(new[] { typeof(EbxFieldType), typeof(string), typeof(EbxFieldType) });
            return new CustomAttributeBuilder(ctor, new object[] { type, baseType, EbxFieldType.Inherited });
        }

        private static Type GetOrBuild(string name, string baseTypeName, Func<List<PropertyDef>> getProps)
        {
            Type baseType = EbxHelper.GetType(baseTypeName);
            string key = name + "|" + baseType?.AssemblyQualifiedName;

            lock (typesLock)
            {
                if (types.TryGetValue(key, out Type existing))
                {
                    return existing;
                }

                string assemblyName = $"LevelEditorPlugin.RuntimeData.{name}.{types.Count}";
                AssemblyBuilder assembly = AssemblyBuilder.DefineDynamicAssembly(new AssemblyName(assemblyName), AssemblyBuilderAccess.Run);
                ModuleBuilder module = assembly.DefineDynamicModule(assemblyName);
                TypeBuilder tb = module.DefineType($"LevelEditorPlugin.Data.{name}", TypeAttributes.Public | TypeAttributes.Class, baseType ?? typeof(object));
                foreach (PropertyDef prop in getProps())
                {
                    DefineProperty(tb, prop);
                }

                Type built = tb.CreateType();
                types[key] = built;
                return built;
            }
        }

        private static void DefineProperty(TypeBuilder tb, PropertyDef prop)
        {
            FieldBuilder field = tb.DefineField("_" + prop.Name, prop.Type, FieldAttributes.Private);
            PropertyBuilder pb = tb.DefineProperty(prop.Name, PropertyAttributes.None, prop.Type, null);
            MethodAttributes attrs = MethodAttributes.Public | MethodAttributes.SpecialName | MethodAttributes.HideBySig;

            MethodBuilder getter = tb.DefineMethod("get_" + prop.Name, attrs, prop.Type, Type.EmptyTypes);
            ILGenerator il = getter.GetILGenerator();
            il.Emit(OpCodes.Ldarg_0);
            il.Emit(OpCodes.Ldfld, field);
            il.Emit(OpCodes.Ret);

            MethodBuilder setter = tb.DefineMethod("set_" + prop.Name, attrs, null, new[] { prop.Type });
            il = setter.GetILGenerator();
            il.Emit(OpCodes.Ldarg_0);
            il.Emit(OpCodes.Ldarg_1);
            il.Emit(OpCodes.Stfld, field);
            il.Emit(OpCodes.Ret);

            pb.SetGetMethod(getter);
            pb.SetSetMethod(setter);
            foreach (CustomAttributeBuilder attr in prop.Attributes)
            {
                pb.SetCustomAttribute(attr);
            }
        }
    }
}
