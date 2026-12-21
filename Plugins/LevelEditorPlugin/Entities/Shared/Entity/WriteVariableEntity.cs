using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "WriteVariableEntityData")]
	public class WriteVariableEntity : WriteVariableBaseEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "WriteVariable";
		public override dynamic Realm => Data.Realm;

		public WriteVariableEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
