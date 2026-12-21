using LevelEditorPlugin.Library;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LevelEditorPlugin.Assets
{
    [ExcludeGames(GW1 = true)]
    [AssetBinding(DataType = "LayerData")]
    public class Layer : PrefabBlueprint
    {
        public new dynamic Data => data;

        public Layer(Guid fileGuid, dynamic inData)
            : base(fileGuid, (object)inData)
        {
        }
    }
}