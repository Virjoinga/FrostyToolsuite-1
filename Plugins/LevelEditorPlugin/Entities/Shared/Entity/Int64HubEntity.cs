using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "Int64HubEntityData")]
	public class Int64HubEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Int64Hub";
		public override dynamic Realm => Data.Realm;

		public Int64HubEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
