using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "TransformHubEntityData")]
	public class TransformHubEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "TransformHub";
		public override dynamic Realm => Data.Realm;
		public override IEnumerable<ConnectionDesc> Properties
		{
			get
			{
				List<ConnectionDesc> outProperties = new List<ConnectionDesc>();
				if (!GameProfile.IsGW1)
				{
					for (int i = 0; i < Data.InputCount; i++)
	                {
						outProperties.Add(new ConnectionDesc() { Name = $"In{i}", Direction = Direction.In });
	                }
				}
				outProperties.Add(new ConnectionDesc("Out", Direction.Out));
				return outProperties;
			}
		}

		public TransformHubEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

