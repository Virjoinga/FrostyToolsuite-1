using FrostySdk;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace LevelEditorPlugin.Library
{
    public static class EbxHelper
    {
        private static readonly ConcurrentDictionary<(string, string), object> enumCache = new ConcurrentDictionary<(string, string), object>();
        private static readonly ConcurrentDictionary<string, Type> typeCache = new ConcurrentDictionary<string, Type>();

        public static Type GetType(string name)
        {
            if (typeCache.TryGetValue(name, out Type type))
            {
                return type;
            }
            type = TypeLibrary.GetType(name);
            if (type != null)
            {
                typeCache[name] = type;
            }
            return type;
        }

        public static dynamic Create(string name)
        {
            return TypeLibrary.CreateObject(name);
        }

        public static dynamic Create(string name, Action<dynamic> init)
        {
            dynamic obj = TypeLibrary.CreateObject(name);
            init(obj);
            return obj;
        }

        public static bool Is(object obj, string name)
        {
            return obj != null && IsType(obj.GetType(), name);
        }

        public static bool IsType(Type type, string name)
        {
            Type checkType = GetType(name);
            return type != null && checkType != null && (type == checkType || type.IsSubclassOf(checkType));
        }

        public static dynamic As(object obj, string name)
        {
            return Is(obj, name) ? obj : null;
        }

        public static dynamic Enum(string enumName, string member)
        {
            return enumCache.GetOrAdd((enumName, member), key => System.Enum.Parse(GetType(key.Item1), key.Item2));
        }

        public static dynamic ToEnum(string enumName, object value)
        {
            return System.Enum.ToObject(GetType(enumName), value);
        }

        public static string EnumName(object value)
        {
            return value?.ToString();
        }

        public static bool EnumEquals(object value, string member)
        {
            return value != null && value.ToString() == member;
        }

        public static bool HasField(object obj, string fieldName)
        {
            return obj != null && obj.GetType().GetProperty(fieldName) != null;
        }

        public static IEnumerable<dynamic> Items(object list)
        {
            if (list == null)
            {
                return Enumerable.Empty<dynamic>();
            }
            return ((IEnumerable)list).Cast<dynamic>();
        }
    }

    public static class GameProfile
    {
        public static bool IsGW1 => ProfilesLibrary.IsLoaded(ProfileVersion.PlantsVsZombiesGardenWarfare);
        public static bool IsGW2 => ProfilesLibrary.IsLoaded(ProfileVersion.PlantsVsZombiesGardenWarfare2);

        public static bool IsActive(Type type)
        {
            ExcludeGamesAttribute exclude = (ExcludeGamesAttribute)Attribute.GetCustomAttribute(type, typeof(ExcludeGamesAttribute), false);
            if (exclude != null && ((exclude.GW1 && IsGW1) || (exclude.GW2 && IsGW2)))
            {
                return false;
            }

            string ns = type.Namespace ?? "";
            if (ns.EndsWith(".GW1"))
            {
                return IsGW1;
            }
            if (ns.EndsWith(".GW2"))
            {
                return IsGW2;
            }
            return true;
        }

        public static bool IsGameSpecific(Type type)
        {
            string ns = type.Namespace ?? "";
            return ns.EndsWith(".GW1") || ns.EndsWith(".GW2");
        }
    }

    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public class ExcludeGamesAttribute : Attribute
    {
        public bool GW1 { get; set; }
        public bool GW2 { get; set; }
    }
}
