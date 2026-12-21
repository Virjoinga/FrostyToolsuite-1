using LevelEditorPlugin.Library;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LevelEditorPlugin.Assets
{
    [AssetBinding(DataType = "SubWorldData")]
    public class SubWorld : SpatialPrefabBlueprint
    {
        public new dynamic Data => data;

        public SubWorld(Guid fileGuid, dynamic inData)
            : base(fileGuid, (object)inData)
        {
        }
    }
}
