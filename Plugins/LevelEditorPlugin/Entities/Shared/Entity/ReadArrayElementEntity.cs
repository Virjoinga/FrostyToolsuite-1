using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "ReadArrayElementEntityData")]
	public class ReadArrayElementEntity : ReadVariableBaseEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ReadArrayElement";
		public override dynamic Realm => Data.Realm;

		public ReadArrayElementEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
