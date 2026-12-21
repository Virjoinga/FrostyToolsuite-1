using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "EnumDebugEntityData")]
	public class EnumDebugEntity : ImpliedEnumTypeLogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "EnumDebug";
		public override dynamic Realm => Data.Realm;

		public EnumDebugEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
