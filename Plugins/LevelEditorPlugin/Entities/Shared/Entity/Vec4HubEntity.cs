using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true)]
	[EntityBinding(DataType = "Vec4HubEntityData")]
	public class Vec4HubEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Vec4Hub";
		public override dynamic Realm => Data.Realm;

		public Vec4HubEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
