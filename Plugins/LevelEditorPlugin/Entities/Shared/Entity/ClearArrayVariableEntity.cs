using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "ClearArrayVariableEntityData")]
	public class ClearArrayVariableEntity : WriteVariableBaseEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ClearArrayVariable";
		public override dynamic Realm => Data.Realm;

		public ClearArrayVariableEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
