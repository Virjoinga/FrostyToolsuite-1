using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "ReadVariableEntityData")]
	public class ReadVariableEntity : ReadVariableBaseEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ReadVariable";
		public override dynamic Realm => Data.Realm;

		public ReadVariableEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
