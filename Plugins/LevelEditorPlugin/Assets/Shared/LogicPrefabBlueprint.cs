using LevelEditorPlugin.Library;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LevelEditorPlugin.Assets
{
    [AssetBinding(DataType = "LogicPrefabBlueprint")]
    public class LogicPrefabBlueprint : PrefabBlueprint
    {
        public new dynamic Data => data;

        public LogicPrefabBlueprint(Guid fileGuid, dynamic inData)
            : base(fileGuid, (object)inData)
        {
        }
    }
}
