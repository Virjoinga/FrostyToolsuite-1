using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true)]
	[EntityBinding(DataType = "Vec2HubEntityData")]
	public class Vec2HubEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Vec2Hub";
		public override dynamic Realm => Data.Realm;

		public Vec2HubEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
