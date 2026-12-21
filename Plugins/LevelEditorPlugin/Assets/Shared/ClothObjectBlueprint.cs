using LevelEditorPlugin.Library;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LevelEditorPlugin.Assets
{
    [AssetBinding(DataType = "ClothObjectBlueprint")]
    public class ClothObjectBlueprint : ObjectBlueprint
    {
        public new dynamic Data => data;

        public ClothObjectBlueprint(Guid fileGuid, dynamic inData)
            : base(fileGuid, (object)inData)
        {
        }
    }
}
