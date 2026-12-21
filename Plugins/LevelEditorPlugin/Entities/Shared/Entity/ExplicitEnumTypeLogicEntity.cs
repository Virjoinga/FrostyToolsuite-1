using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "ExplicitEnumTypeLogicEntityData")]
	public class ExplicitEnumTypeLogicEntity : EnumLogicEntityBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "ExplicitEnumTypeLogic";
		public override dynamic Realm => Data.Realm;

		public ExplicitEnumTypeLogicEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
