using FrostySdk;
using FrostySdk.Ebx;
using FrostySdk.IO;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Frosty.Core.Projects
{
    internal static class GitTests
    {
        public static void Run()
        {
            string root = Directory.CreateTempSubdirectory("frosty-git-").FullName;
            try
            {
                var git = new Git(root);
                try
                {
                    git.Run(root, "--version");
                }
                catch (Win32Exception ex) when (ex.NativeErrorCode == 2)
                {
                    Console.WriteLine("SKIP: Git folder collaboration test requires git on PATH.");
                    return;
                }
                Collaborate(root, git);
            }
            finally
            {
                if (OperatingSystem.IsWindows())
                    foreach (string file in Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories))
                    {
                        FileAttributes attributes = File.GetAttributes(file);
                        if ((attributes & FileAttributes.ReadOnly) != 0)
                            File.SetAttributes(file, attributes & ~FileAttributes.ReadOnly);
                    }
                Directory.Delete(root, true);
            }
            Console.WriteLine("PASS: Git folder collaboration");
        }

        private static void Collaborate(string root, Git git)
        {
            const string firstName = "Gameplay/First";
            const string secondName = "Gameplay/Second";
            string source = Directory.CreateDirectory(Path.Combine(root, "source")).FullName;
            string first = Path.Combine(root, "first");
            string second = Path.Combine(root, "second");
            string Manifest(string repository) => Path.Combine(repository, ProjectPathMap.Manifest);

            git.Run(source, "init", "--quiet");
            git.Run(source, "symbolic-ref", "HEAD", "refs/heads/main");
            var state = new ProjectState { Profile = ProfilesLibrary.ProfileName };
            foreach (string name in new[] { firstName, secondName })
            {
                dynamic skeleton = TypeLibrary.CreateObject("SkeletonAsset");
                skeleton.Name = new CString(name);
                skeleton.BoneNames.Add(new CString("base"));
                var graph = new EbxAsset((object)skeleton);
                state.Assets.Add(new ProjectAsset { Name = name, Kind = "ebx", Id = graph.FileGuid, Graph = graph });
            }
            state.Assets.Add(new ProjectAsset { Name = "Meshes/Example", Kind = "res", Data = [10, 13, 10, 0, 255] });
            new FolderProjectStorage().Write(Manifest(source), state, true);
            git.Run(source, "add", "--all");
            git.Run(source, "commit", "--quiet", "-m", "Create folder project");
            string[] tracked = git.Run(source, "ls-files").Split('\n', StringSplitOptions.RemoveEmptyEntries);
            Check(tracked.Contains(".gitattributes") && tracked.Contains(".gitignore") &&
                tracked.All(path => !path.StartsWith(".frosty/", StringComparison.Ordinal)),
                "The Git index omitted project defaults or contained private transaction data.");

            string autocrlf = OperatingSystem.IsWindows() ? "core.autocrlf=true" : "core.autocrlf=input";
            git.Run(root, "clone", "--quiet", "--no-hardlinks", "--config", autocrlf, source, first);
            git.Run(root, "clone", "--quiet", "--no-hardlinks", "--config", autocrlf, source, second);
            Check(!File.ReadAllBytes(Path.Combine(first, "EBX", firstName + ".yaml")).Contains((byte)'\r'),
                "Git checkout changed the EBX YAML line endings.");

            FolderProjectStorage Edit(string repository, string assetName, string value, out ProjectState project)
            {
                var storage = new FolderProjectStorage();
                project = storage.Read(Manifest(repository));
                ChangeBone(project, assetName, value);
                storage.Write(Manifest(repository), project, false);
                git.Run(repository, "add", "--all");
                Check(git.Run(repository, "diff", "--cached", "--name-only").Trim() == "EBX/" + assetName + ".yaml",
                    "Editing one EBX graph changed unrelated tracked paths.");
                git.Run(repository, "commit", "--quiet", "-m", "Edit " + assetName);
                return storage;
            }

            var firstStorage = Edit(first, firstName, "contributor one", out ProjectState firstState);
            Edit(second, secondName, "contributor two", out _);
            git.Run(first, "fetch", "--quiet", second, "main");
            git.Run(first, "merge", "--quiet", "--no-ff", "--no-edit", "FETCH_HEAD");
            ChangeBone(firstState, firstName, "stale session");
            try
            {
                firstStorage.Write(Manifest(first), firstState, false);
                throw new Exception("An open project overwrote an external Git merge.");
            }
            catch (IOException) { }
            Check(git.Run(first, "status", "--porcelain").Length == 0, "The rejected save changed the Git working tree.");

            var merged = firstStorage.Read(Manifest(first));
            Check(Bone(merged, firstName) == "contributor one" && Bone(merged, secondName) == "contributor two",
                "The merged project lost a contributor's edit.");
            Check(merged.Assets.Single(a => a.Kind == "res").Data.SequenceEqual(new byte[] { 10, 13, 10, 0, 255 }),
                "Git altered the RES payload.");
            firstStorage.Write(Manifest(first), merged, false);
            firstStorage.Write(Manifest(first), merged, false);
            Check(git.Run(first, "status", "--porcelain").Length == 0, "An unchanged save caused Git changes.");

            string key = "EBX/" + secondName + ".yaml";
            string graphPath = Path.Combine(first, key);
            string token = Guid.NewGuid().ToString("N");
            string journal = Path.Combine(first, FolderSaveTransaction.Journal);
            byte[] before = File.ReadAllBytes(graphPath);
            byte[] interrupted = Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(before)
                .Replace("contributor two", "interrupted save", StringComparison.Ordinal));
            File.WriteAllBytes(Path.Combine(first, ".frosty", token + ".old"), before);
            File.WriteAllBytes(journal, JsonSerializer.SerializeToUtf8Bytes(new[]
            {
                new FolderSaveTransaction.Change(key, token, ProjectPathMap.Digest(before), ProjectPathMap.Digest(interrupted))
            }));
            File.WriteAllBytes(graphPath, interrupted);
            Check(git.Run(first, "status", "--porcelain").Trim() == "M " + key,
                "The interrupted save exposed transaction data to Git.");
            Check(Bone(firstStorage.Read(Manifest(first)), secondName) == "contributor two" && !File.Exists(journal) &&
                git.Run(first, "status", "--porcelain").Length == 0, "Recovery did not restore the Git working tree.");
        }

        private static void ChangeBone(ProjectState state, string name, string value) =>
            ((dynamic)state.Assets.Single(a => a.Name == name).Graph.RootObject).BoneNames[0] = new CString(value);

        private static string Bone(ProjectState state, string name) =>
            (string)((dynamic)state.Assets.Single(a => a.Name == name).Graph.RootObject).BoneNames[0];

        private static void Check(bool condition, string message)
        {
            if (!condition)
                throw new Exception(message);
        }

        private sealed class Git(string root)
        {
            public string Run(string directory, params string[] arguments)
            {
                var start = new ProcessStartInfo("git")
                {
                    WorkingDirectory = directory,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };
                foreach (string variable in start.Environment.Keys.Where(key =>
                    key.StartsWith("GIT_", StringComparison.OrdinalIgnoreCase)).ToArray())
                    start.Environment.Remove(variable);
                start.Environment["GIT_CONFIG_NOSYSTEM"] = "1";
                start.Environment["GIT_CONFIG_GLOBAL"] = Path.Combine(root, "gitconfig");
                start.Environment["GIT_TERMINAL_PROMPT"] = "0";
                foreach (string argument in new[] { "-c", "user.name=Frosty Test", "-c", "user.email=frosty@example.invalid",
                    "-c", "core.hooksPath=" + Path.Combine(root, "inactive-hooks") })
                    start.ArgumentList.Add(argument);
                foreach (string argument in arguments)
                    start.ArgumentList.Add(argument);
                using var process = Process.Start(start);
                Task<string> output = process.StandardOutput.ReadToEndAsync();
                Task<string> error = process.StandardError.ReadToEndAsync();
                if (!process.WaitForExit(30_000))
                {
                    process.Kill(entireProcessTree: true);
                    process.WaitForExit();
                    throw new TimeoutException($"Git {arguments[0]} did not finish within 30 seconds.");
                }
                if (process.ExitCode != 0)
                    throw new IOException($"Git {arguments[0]} exited with code {process.ExitCode}. {error.GetAwaiter().GetResult()}");
                return output.GetAwaiter().GetResult().Replace("\r\n", "\n", StringComparison.Ordinal);
            }
        }
    }
}
