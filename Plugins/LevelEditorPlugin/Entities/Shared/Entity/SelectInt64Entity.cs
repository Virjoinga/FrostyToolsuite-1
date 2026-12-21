using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "SelectInt64EntityData")]
	public class SelectInt64Entity : SelectPropertyEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SelectInt64";
		public override dynamic Realm => Data.Realm;

		public SelectInt64Entity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
