using System;
using System.Collections.Generic;

namespace FrostySdk.Managers.Entries
{
    public class ChunkAssetEntry : AssetEntry
    {
        public override string Name => Id.ToString();
        public override string Type => "Chunk";
        public override string AssetType => "chunk";

        public Guid Id;
        public uint BundledSize;
        public uint LogicalOffset;
        public uint LogicalSize;
        public uint RangeStart;
        public uint RangeEnd;

        public int H32;
        public int FirstMip = -1;
        public bool TocChunkSpecialHack;
        public List<int> SuperBundles = new List<int>();
        public List<int> AddedSuperBundles = new List<int>();
        private (int H32, int FirstMip)? m_originalMetadata;
        public override bool IsDirectlyModified => AddedSuperBundles.Count != 0 || m_originalMetadata.HasValue || base.IsDirectlyModified;

        public void SetProjectMetadata(int h32, int firstMip)
        {
            m_originalMetadata ??= (H32, FirstMip);
            H32 = h32;
            FirstMip = firstMip;
        }

        public override void ClearModifications()
        {
            base.ClearModifications();
            if (m_originalMetadata.HasValue)
            {
                (H32, FirstMip) = m_originalMetadata.Value;
                m_originalMetadata = null;
            }
        }

        /// <summary>
        /// Adds the current asset to the specified superbundle
        /// </summary>
        public bool AddToSuperBundle(int sbId)
        {
            if (IsInSuperBundle(sbId))
            {
                return false;
            }

            AddedSuperBundles.Add(sbId);
            IsDirty = true;

            return true;
        }

        /// <summary>
        /// Returns true if asset is in the specified superbundle
        /// </summary>
        public bool IsInSuperBundle(int sbId) => SuperBundles.Contains(sbId) || AddedSuperBundles.Contains(sbId);
    }
}