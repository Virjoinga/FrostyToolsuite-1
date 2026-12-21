using LevelEditorPlugin.Library;
using LevelEditorPlugin.Editors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FrostySdk.Ebx;

namespace LevelEditorPlugin.Assets
{
    public class Blueprint : Asset
    {
        public dynamic Data => data;

        public Blueprint(Guid fileGuid, dynamic inData)
            : base(fileGuid, (object)inData)
        {
        }

        public virtual dynamic CreateEntityData()
        {
            return null;
        }

        public string GetNextAvailablePropertyValue()
        {
            int index = 0;
            dynamic interfaceDesc = LevelEditorPlugin.Editors.Utils.GetObjectAs(Data.Interface, "InterfaceDescriptorData");

            while (EbxHelper.Items((object)interfaceDesc.Fields).FirstOrDefault(f => ((string)f.Name).Equals($"PropertyValue_{index}")) != null)
                index++;

            return $"PropertyValue_{index}";
        }
    }
}
