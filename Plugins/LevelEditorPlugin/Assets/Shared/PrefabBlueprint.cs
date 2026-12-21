using LevelEditorPlugin.Library;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LevelEditorPlugin.Assets
{
    public class PrefabBlueprint : Blueprint
    {
        public new dynamic Data => data;
        public List<dynamic> PropertyConnections { get; protected set; } = new List<dynamic>();
        public List<dynamic> EventConnections { get; protected set; } = new List<dynamic>();
        public List<dynamic> LinkConnections { get; protected set; } = new List<dynamic>();

        public PrefabBlueprint(Guid fileGuid, dynamic inData)
            : base(fileGuid, (object)inData)
        {
        }
    }
}
