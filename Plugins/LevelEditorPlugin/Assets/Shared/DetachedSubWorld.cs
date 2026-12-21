using LevelEditorPlugin.Library;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LevelEditorPlugin.Assets
{
    [ExcludeGames(GW1 = true, GW2 = true)]
    [AssetBinding(DataType = "DetachedSubWorldData")]
    public class DetachedSubWorld : SubWorld
    {
        public new dynamic Data => data;

        public DetachedSubWorld(Guid fileGuid, dynamic inData)
            : base(fileGuid, (object)inData)
        {
        }
    }
}