using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using Frosty.Core.Projects;
using FrostySdk;

if (args.Length >= 3 && args[1] == "--game")
    for (int i = 2; i < Math.Min(args.Length, 5); i++)
        args[i] = Path.GetFullPath(args[i]);
Directory.SetCurrentDirectory(AppContext.BaseDirectory);
if (OperatingSystem.IsLinux())
    NativeLibrary.SetDllImportResolver(typeof(ProfilesLibrary).Assembly, (name, _, _) =>
        name == "thirdparty/liblz4.so.1.8.0.dll" ? NativeLibrary.Load("liblz4.so.1") : IntPtr.Zero);
if (args is ["--baseline", var directory, var route])
{
    ProfilesLibrary.Initialize(Array.Empty<Profile>());
    ProfilesLibrary.Initialize("PVZ.Main_Win64_Retail");
    OriginalComparison.Run(directory, route);
    return;
}
bool pvz1 = Array.IndexOf(args, "--pvz1") >= 0;
bool pvz2 = Array.IndexOf(args, "--pvz2") >= 0;
ProfilesLibrary.Initialize(Array.Empty<Profile>());
ProfilesLibrary.Initialize(pvz1 ? "PVZ.Main_Win64_Retail" : pvz2 ? "GW2.Main_Win64_Retail" : "PVZBattleforNeighborville");
var sdk = Assembly.LoadFrom(Path.GetFullPath("Profiles/" + ProfilesLibrary.SDKFilename + ".dll"));
AppDomain.CurrentDomain.AssemblyResolve += (_, e) => e.Name.StartsWith("EbxClasses", StringComparison.Ordinal) ? sdk : null;
TypeLibrary.Initialize(true);
Console.WriteLine(ProfilesLibrary.ProfileName + " - " + sdk.Location);
if (args is ["--pvz1" or "--pvz2" or "--bfn", "--game", var game, .. var options])
{
    IntegrationTests.InstalledGame(game, options);
    return;
}
if (pvz1)
{
    BinaryTests.Run();
    LegacyTests.Run();
    BinaryTests.RunPvz1(sdk);
    GraphTests.RunPvz1();
    IntegrationTests.Run();
    PluginTests.Run();
}
else if (!pvz2)
{
    GraphTests.Run();
    FolderTests.Run();
    GitTests.Run();
}
if (pvz2 || Array.IndexOf(args, "--sweep") >= 0) GraphTests.Sweep();
Console.WriteLine("PASS");
