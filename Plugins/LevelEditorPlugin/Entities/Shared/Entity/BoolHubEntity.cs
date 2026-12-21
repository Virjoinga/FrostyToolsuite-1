using LevelEditorPlugin.Library;
using FrostySdk;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "BoolHubEntityData")]
	public class BoolHubEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "BoolHub";
		public override dynamic Realm => Data.Realm;
		public override IEnumerable<ConnectionDesc> Properties
		{
			get
			{
				List<ConnectionDesc> outProperties = new List<ConnectionDesc>();
				if (!GameProfile.IsGW1 && !GameProfile.IsGW2)
				{
					for (int i = 0; i < Data.HashedInput.Count; i++)
					{
						outProperties.Add(new ConnectionDesc() { Name = Utils.GetString((int)Data.HashedInput[i]), Direction = Direction.In });
					}
					outProperties.Add(new ConnectionDesc("Out", Direction.Out));
				}
				return outProperties;
			}
		}

		public BoolHubEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

