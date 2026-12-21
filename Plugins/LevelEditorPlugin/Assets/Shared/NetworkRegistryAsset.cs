using LevelEditorPlugin.Library;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LevelEditorPlugin.Assets
{
    [AssetBinding(DataType = "NetworkRegistryAsset")]
    public class NetworkRegistryAsset : Asset
    {
        public dynamic Data => data;

        public NetworkRegistryAsset(Guid fileGuid, dynamic inData)
            : base(fileGuid, (object)inData)
        {
        }
    }
}
