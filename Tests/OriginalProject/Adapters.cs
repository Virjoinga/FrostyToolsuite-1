// Test doubles for WPF and plugin discovery only. The original project codec and SDK run unmodified.
// Non-fixture operations throw to fail the comparison if these paths are reached.
using System;
using System.IO;

using FrostySdk;
using FrostySdk.IO;
using FrostySdk.Managers;
using Frosty.Core.Handlers;
namespace Frosty.Controls { }
namespace Frosty.Core.Windows
{
    public class FrostyTaskWindow { public static void Show(string a, string b, Action<FrostyTaskWindow> act) => act(new()); public void Update(string text) { } }
}
namespace Frosty.Core.IO
{
    public class FrostyModWriter : IDisposable
    {
        public FrostyModWriter(Stream s, object o) => throw new NotSupportedException();
        public void WriteProject(object o) => throw new NotSupportedException();
        public void Dispose() { }
    }
}
namespace Frosty.Core
{
    public static class Config { public static string Get(string k, string v) => v; }
    public class Plugins
    {
        public string[] CustomAssetHandlers => Array.Empty<string>();
        public ICustomAssetCustomActionHandler GetCustomAssetHandler(string type) => throw new NotSupportedException();
        public object GetCustomHandler(object kind) => null;
        public void LogError(string m, params object[] args) => throw new Exception(m);
    }
    public static class App
    {
        public static FileSystemManager FileSystemManager = new FileSystemManager(".");
        public static AssetManager AssetManager = new AssetManager(FileSystemManager, new ResourceManager(FileSystemManager));
        public static Plugins PluginManager = new(), Logger = new();
        public static void ClearProfileData() => throw new NotSupportedException();
        public static void LoadProfile(string name) => throw new NotSupportedException();
    }
}
namespace Frosty.Core.Handlers
{
    public interface ICustomAssetCustomActionHandler
    {
        bool SaveToProject(NativeWriter w);
        void LoadFromProject(uint v, NativeReader r, string type);
    }
    public class LegacyCustomActionHandler : ICustomAssetCustomActionHandler
    {
        public bool SaveToProject(NativeWriter w) { w.WriteNullTerminatedString("legacy"); w.Write(0); return true; }
        public void LoadFromProject(uint v, NativeReader r, string type) { if (type != "legacy" || r.ReadInt() != 0 || r.Position != r.Length) throw new InvalidDataException(); }
    }
}
