using Frosty.Core.Mod;
using FrostySdk;
using FrostySdk.IO;
using FrostySdk.Managers.Entries;
using System;
using System.Collections.Generic;

namespace Frosty.Core.Projects
{
    public enum ProjectFormat { SingleFile, Folder }

    // Session owns the graph and byte buffers until the synchronous operation completes.
    // All references in the snapshot use portable keys, never game catalog indices.
    internal sealed class ProjectState
    {
        public string Profile { get; set; }
        public uint GameVersion { get; set; }
        public long CreatedTicks { get; set; }
        public long ModifiedTicks { get; set; }
        public ModSettings Settings { get; set; } = new();
        public List<ProjectBundle> Bundles { get; set; } = new();
        public List<string> SuperBundles { get; set; } = new();
        public List<ProjectAsset> Assets { get; set; } = new();
        public List<ProjectSection> Sections { get; set; } = new();
    }

    internal record ProjectBundle(string Name, string SuperBundle, BundleType Type);
    internal record ProjectLink(string Type, string Name);
    // Bytes include the original null-terminated handler key. Count may exceed one for an opaque tail.
    internal record ProjectSection(string Type, uint Version, byte[] Bytes, int Count = 1);

    internal sealed class ProjectAsset
    {
        // The merge planner replaces lists on the copy. Payload buffers and graphs remain read-only.
        internal ProjectAsset CopyForMerge() => (ProjectAsset)MemberwiseClone();

        public string Kind { get; set; } // ebx, res, chunk
        public string Name { get; set; } // chunk uses canonical GUID string
        public Guid Id { get; set; } // EBX file or chunk
        public string OriginalName { get; set; }
        public bool Added { get; set; }
        public List<ProjectLink> Links { get; set; } = new();
        public List<string> RemovedBundles { get; set; } = new();
        public List<string> Bundles { get; set; } = new();
        public List<string> SuperBundles { get; set; } = new();
        public bool Transient { get; set; }
        public string UserData { get; set; } = "";
        public EbxAsset Graph { get; set; }
        public List<Guid> CustomDependencies { get; set; } = new();
        public bool Custom { get; set; } // Data holds ModifiedResource.Save() envelope
        public byte[] Data { get; set; }
        public bool HasData => Graph != null || Data != null;
        public Sha1 Hash { get; set; }
        public long OriginalSize { get; set; }
        public ulong Rid { get; set; }
        public uint ResType { get; set; }
        public byte[] AddedMeta { get; set; }
        public byte[] ResMeta { get; set; }
        public int AddedH32 { get; set; }
        public int H32 { get; set; }
        public int FirstMip { get; set; } = -1;
        public uint LogicalOffset { get; set; }
        public uint LogicalSize { get; set; }
        public uint RangeStart { get; set; }
        public uint RangeEnd { get; set; }
        public bool AddToChunkBundle { get; set; } = true;
        // A hint only. Providers must still compare the inventory for removals.
        public bool Dirty { get; set; } = true;
    }

    internal interface IProjectStorage
    {
        string Probe(string path);
        ProjectState Read(string path);
        void Write(string path, ProjectState state, bool saveAs);
    }
}
