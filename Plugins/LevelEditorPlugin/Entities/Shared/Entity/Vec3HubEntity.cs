using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true)]
	[EntityBinding(DataType = "Vec3HubEntityData")]
	public class Vec3HubEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Vec3Hub";
		public override dynamic Realm => Data.Realm;
		public override IEnumerable<ConnectionDesc> Properties
		{
			get
            {
				List<ConnectionDesc> outProperties = new List<ConnectionDesc>();
				for (int i = 0; i < Data.InputCount; i++)
                {
					outProperties.Add(new ConnectionDesc() { Name = $"In{i}", Direction = Direction.In });
                }
				outProperties.Add(new ConnectionDesc("Out", Direction.Out));
				return outProperties;
            }
		}

		public Vec3HubEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
