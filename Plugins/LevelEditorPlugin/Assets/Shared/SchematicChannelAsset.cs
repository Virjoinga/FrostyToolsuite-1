using LevelEditorPlugin.Library;
using LevelEditorPlugin.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LevelEditorPlugin.Assets
{
    [AssetBinding(DataType = "SchematicChannelAsset")]
    public class SchematicChannelAsset : Asset
    {
        public dynamic Data => data;

        protected List<SchematicChannelEntity> entities = new List<SchematicChannelEntity>();

        public SchematicChannelAsset(Guid fileGuid, dynamic inData)
            : base(fileGuid, (object)inData)
        {
        }

        public void AddEntity(SchematicChannelEntity inEntity)
        {
            entities.Add(inEntity);
        }

        public void OnEvent(SchematicChannelEntity callee, int eventHash)
        {
            foreach (SchematicChannelEntity entity in entities)
            {
                if (entity == callee)
                    continue;

                IEvent evt = entity.GetEvent(eventHash);
                if (evt != null)
                {
                    evt.Execute();
                }
            }
        }

        public void OnPropertyUpdated(SchematicChannelEntity callee, IProperty property)
        {
            foreach (SchematicChannelEntity entity in entities)
            {
                if (entity == callee)
                    continue;

                IProperty dstProperty = entity.GetProperty(property.NameHash);
                if (dstProperty != null)
                {
                    dstProperty.Value = property.Value;
                }
            }
        }
    }
}
