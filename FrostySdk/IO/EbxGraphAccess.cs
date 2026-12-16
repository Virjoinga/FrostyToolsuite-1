using System;
using System.Collections.Generic;
using System.IO;

namespace FrostySdk.IO
{
    // Unlike the editing constructor, rehydrating a project must not generate new identities,
    // recalculate roots, or prune nodes by calling Update().
    public static class EbxGraphAccess
    {
        public static int GetReferenceCount(EbxAsset asset, int index) => asset.refCounts[index];

        public static EbxAsset Restore(Guid fileGuid, IEnumerable<object> objects,
            IEnumerable<int> referenceCounts, IEnumerable<Guid> dependencies)
        {
            var asset = new EbxAsset
            {
                fileGuid = fileGuid,
                objects = new List<object>(objects),
                refCounts = new List<int>(referenceCounts),
                dependencies = new List<Guid>(dependencies),
                offsetsMap = new Dictionary<string, long>()
            };
            if (asset.objects.Count == 0 || asset.objects.Count != asset.refCounts.Count ||
                asset.refCounts.Exists(count => count < 0) || asset.objects.Contains(null))
                throw new InvalidDataException("Invalid EBX object or reference count table.");
            asset.OnLoadComplete();
            return asset;
        }
    }
}
