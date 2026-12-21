using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "ForEachVariableEntityData")]
	public class ForEachVariableEntity : ReadVariableBaseEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ForEachVariable";
		public override dynamic Realm => Data.Realm;

		public ForEachVariableEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
