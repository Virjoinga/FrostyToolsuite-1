using LevelEditorPlugin.Library;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LevelEditorPlugin.Assets
{
    [AssetBinding(DataType = "EffectBlueprint")]
    public class EffectBlueprint : ObjectBlueprint
    {
        public new dynamic Data => data;

        public EffectBlueprint(Guid fileGuid, dynamic inData)
            : base(fileGuid, (object)inData)
        {
        }
    }
}
