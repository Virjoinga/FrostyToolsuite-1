using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "ImpliedEnumTypeLogicEntityData")]
	public class ImpliedEnumTypeLogicEntity : EnumLogicEntityBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "ImpliedEnumTypeLogic";
		public override dynamic Realm => Data.Realm;

		public ImpliedEnumTypeLogicEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
