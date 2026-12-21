using LevelEditorPlugin.Library;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LevelEditorPlugin.Assets
{
    [AssetBinding(DataType = "SpatialPrefabBlueprint")]
    public class SpatialPrefabBlueprint : PrefabBlueprint
    {
        public new dynamic Data => data;

        public SpatialPrefabBlueprint(Guid fileGuid, dynamic inData)
            : base(fileGuid, (object)inData)
        {
        }

        public override dynamic CreateEntityData()
        {
            // @hack: this will not work for when wanting to create real entity datas
            if (GameProfile.IsGW1)
            {
                return EbxHelper.Create("ReferenceObjectData", o0 => { o0.Blueprint = ToPointerRef(); });
            }
            else
            {
                return EbxHelper.Create("ObjectReferenceObjectData", o0 => { o0.Blueprint = ToPointerRef(); });
            }
        }
    }
}
