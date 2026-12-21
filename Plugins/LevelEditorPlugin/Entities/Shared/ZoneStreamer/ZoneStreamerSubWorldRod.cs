using LevelEditorPlugin.Library;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LevelEditorPlugin.Entities
{
    [ExcludeGames(GW1 = true, GW2 = true)]
    [EntityBinding(DataType = "ZoneStreamerSubWorldRod")]
    public class ZoneStreamerSubWorldRod : SubWorldReferenceObject
    {
        public new dynamic Data => data;

        public ZoneStreamerSubWorldRod(dynamic inData, Entity inParent)
            : base((object)inData, inParent)
        {
        }
    }
}