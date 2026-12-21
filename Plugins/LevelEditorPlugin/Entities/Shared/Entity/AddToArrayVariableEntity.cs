using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "AddToArrayVariableEntityData")]
	public class AddToArrayVariableEntity : WriteVariableBaseEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "AddToArrayVariable";
		public override dynamic Realm => Data.Realm;

		public AddToArrayVariableEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
