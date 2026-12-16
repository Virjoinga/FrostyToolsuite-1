using System;
using System.IO;
using System.Linq;
using FrostySdk;
using FrostySdk.Managers.Entries;

namespace Frosty.Core.Projects
{
    internal static class OriginalComparison
    {
        public static void Run(string directory, string route)
        {
            foreach (int v in new[] { 16, 17 })
            {
                var binary = new SingleFileProjectStorage(strictConversion: true);
                string source = Path.Combine(directory, $"base{v}.fbproject");
                string target = Path.Combine(directory, $"new{v}.fbproject");
                var state = route == "new-folder" ? FreshProject(v) : binary.Read(source);
                if (route != "direct")
                {
                    string path = Path.Combine(directory, route + v, "project.yaml");
                    new FolderProjectStorage().Write(path, state, true);
                    state = new FolderProjectStorage().Read(path);
                }
                binary.Write(target, state, true);
                if (route != "new-folder" && !File.ReadAllBytes(source).SequenceEqual(File.ReadAllBytes(target)))
                    throw new InvalidDataException($"v{v} {route} bytes differ");
                Console.WriteLine($"v{v} {route} wrote {new FileInfo(target).Length} bytes");
            }
        }

        // An independent folder-first project with the identities expected by the original reader.
        private static ProjectState FreshProject(int version)
        {
            Guid chunk = new("abcdef01-0203-0405-0607-08090a0b0c0d");
            var state = new ProjectState
            {
                Profile = ProfilesLibrary.ProfileName,
                Bundles = { new ProjectBundle("bundle", "super", BundleType.BlueprintBundle) },
                Assets =
                {
                    new ProjectAsset
                    {
                        Name = "object", Kind = "ebx", Id = new Guid("cdabef01-0203-0405-0607-08090a0b0c0d"),
                        OriginalName = version == 17 ? "old" : null, Bundles = { "bundle" },
                        Links = { new ProjectLink("res", "tex") }
                    },
                    new ProjectAsset
                    {
                        Name = "tex", Kind = "res", Added = true, Rid = 1, ResType = 91, AddedMeta = new byte[16],
                        Data = [1, 2, 3, 4], Hash = new Sha1(Enumerable.Repeat((byte)5, 20).ToArray()),
                        OriginalSize = 65536, Links = { new ProjectLink("chunk", chunk.ToString()) }
                    },
                    new ProjectAsset
                    {
                        Kind = "chunk", Name = chunk.ToString(), Id = chunk, Added = true, H32 = 93, FirstMip = -3,
                        SuperBundles = { "super" }, Data = [4, 3, 2, 1]
                    }
                },
                Sections = { new ProjectSection("legacy", 16, "legacy\0\0\0\0\0"u8.ToArray()) }
            };
            state.Settings.Title = "Folder-first";
            state.Settings.SetScreenshot(2, [4, 5, 6]);
            return state;
        }
    }
}
