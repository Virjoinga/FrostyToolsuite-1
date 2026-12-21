using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "ReadVariableBaseEntityData")]
	public class ReadVariableBaseEntity : VariableBaseEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ReadVariableBase";
		public override dynamic Realm => Data.Realm;

		public ReadVariableBaseEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
