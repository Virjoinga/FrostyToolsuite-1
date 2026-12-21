using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "WriteVariableBaseEntityData")]
	public class WriteVariableBaseEntity : VariableBaseEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "WriteVariableBase";
		public override dynamic Realm => Data.Realm;

		public WriteVariableBaseEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
