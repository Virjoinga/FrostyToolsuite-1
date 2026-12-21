using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "VariableBaseEntityData")]
	public class VariableBaseEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "VariableBase";
		public override dynamic Realm => Data.Realm;

		public VariableBaseEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
