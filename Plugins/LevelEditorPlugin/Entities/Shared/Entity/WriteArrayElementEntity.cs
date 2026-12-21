using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "WriteArrayElementEntityData")]
	public class WriteArrayElementEntity : WriteVariableBaseEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "WriteArrayElement";
		public override dynamic Realm => Data.Realm;

		public WriteArrayElementEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
