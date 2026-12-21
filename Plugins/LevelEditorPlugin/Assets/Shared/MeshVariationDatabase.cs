using FrostySdk.Managers.Entries;
using LevelEditorPlugin.Library;
using Frosty.Core;
using FrostySdk.Ebx;
using FrostySdk.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FrostySdk.IO;

namespace LevelEditorPlugin.Assets
{
    [AssetBinding(DataType = "MeshVariationDatabase")]
    public class MeshVariationDatabase : Asset
    {
        public dynamic Data => data;

        private static Dictionary<uint, FrostySdk.IO.EbxImportReference> variationNameCache = new Dictionary<uint, FrostySdk.IO.EbxImportReference>();

        public MeshVariationDatabase(Guid fileGuid, dynamic inData)
            : base(fileGuid, (object)inData)
        {
        }

        public PointerRef GetVariation(uint variationHash)
        {
            if (variationHash == 0)
                return new PointerRef();

            if (variationNameCache.Count == 0)
            {
                foreach (EbxAssetEntry ebxEntry in App.AssetManager.EnumerateEbx("ObjectVariation"))
                {
                    EbxAsset ebxAsset = App.AssetManager.GetEbx(ebxEntry);
                    dynamic variation = EbxHelper.As(ebxAsset.RootObject, "ObjectVariation");

                    variationNameCache.Add(variation.NameHash, new FrostySdk.IO.EbxImportReference() { FileGuid = ebxEntry.Guid, ClassGuid = ebxAsset.RootInstanceGuid });
                }
            }

            if (!variationNameCache.ContainsKey(variationHash))
            {
                // @todo: what to do when variation cannot be found
                return new PointerRef();
            }
            return new PointerRef(variationNameCache[variationHash]);
        }
    }
}
