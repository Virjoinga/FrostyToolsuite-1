using System;
using System.Linq;
using System.IO;
using FrostySdk;
using FrostySdk.Managers.Entries;
using Frosty.Core;
ProfilesLibrary.Initialize(Array.Empty<Profile>());
ProfilesLibrary.Initialize("PVZ.Main_Win64_Retail");
var id = Guid.Parse("abcdef01-0203-0405-0607-08090a0b0c0d");
var ebxid = Guid.Parse("cdabef01-0203-0405-0607-08090a0b0c0d");
int version = int.Parse(args[0]);
var p = new FrostyProject();
var am = App.AssetManager;
am.AddSuperBundle("super").Added = false;
if (args[1] == "save")
{
    p.ModSettings.Title = "Title";
    p.ModSettings.Author = "Author";
    p.ModSettings.Category = "Cat";
    p.ModSettings.Version = "1";
    p.ModSettings.Description = "Desc";
    p.ModSettings.Icon = new byte[] { 1, 2 };
    p.ModSettings.SetScreenshot(2, new byte[] { 4, 5, 6 });
    am.AddBundle("bundle", BundleType.BlueprintBundle, 0);
    var ebx = new EbxAssetEntry { Name = version == 17 ? "old" : "object", Guid = ebxid, AddedBundles = { 0 } };
    var res = new ResAssetEntry
    {
        Name = "tex",
        ResRid = ulong.MaxValue,
        ResType = 91,
        ResMeta = new byte[16],
        AddedBundles = { 0 },
        ModifiedEntry = new ModifiedAssetEntry
        {
            Sha1 = new Sha1(Enumerable.Range(1, 20).Select(x => (byte)x).ToArray()),
            OriginalSize = 65536,
            Data = new byte[] { 1, 2, 3, 4 },
            ResMeta = new byte[16],
            UserData = "resource"
        }
    };
    var chunk = new ChunkAssetEntry
    {
        Id = id,
        H32 = 12,
        AddedBundles = { 0 },
        AddedSuperBundles = { 0 },
        ModifiedEntry = new ModifiedAssetEntry
        {
            Sha1 = new Sha1(Enumerable.Range(41, 20).Select(x => (byte)x).ToArray()),
            Data = new byte[] { 4, 3, 2, 1 },
            UserData = "chunk",
            LogicalSize = 42,
            LogicalOffset = 12,
            RangeStart = 5,
            RangeEnd = 46,
            FirstMip = -3,
            H32 = 93,
            AddToChunkBundle = false
        }
    };
    am.AddEbx(ebx);
    ebx.IsAdded = false;
    am.AddRes(res);
    am.AddChunk(chunk);
    if (version == 17 && !am.RestoreEbxRename(ebx, "old", "object")) throw new Exception();
    ebx.LinkedAssets.Add(res);
    res.LinkedAssets.Add(chunk);
    p.Save($"base{version}.fbproject");
}
else
{
    var seed = new EbxAssetEntry { Name = version == 17 ? "old" : "object", Guid = ebxid }; am.AddEbx(seed); seed.IsAdded = false;
    if (!p.Load($"new{version}.fbproject")) throw new Exception("Cannot load");
    var ebx = am.GetEbxEntry(ebxid);
    var res = am.GetResEntry("tex");
    var chunk = am.GetChunkEntry(id);
    if (ebx.Name != "object" || ebx.OriginalName != (version == 17 ? "old" : null) || ebx.LinkedAssets.Single() != res || res.LinkedAssets.Single() != chunk ||
    res.ModifiedEntry.OriginalSize != 65536 || res.ModifiedEntry.Data[3] != 4 || chunk.ModifiedEntry.Data[3] != 1 || chunk.ModifiedEntry.H32 != 93 ||
    chunk.ModifiedEntry.FirstMip != -3 || chunk.AddedSuperBundles.Single() != 0 || p.ModSettings.GetScreenshot(2)[2] != 6) throw new Exception("Wrong payload");
}
Console.WriteLine($"Original {args[1]} v{version} OK.");
