using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "EnumIntSourceEntityData")]
	public class EnumIntSourceEntity : ExplicitEnumTypeLogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "EnumIntSource";
		public override dynamic Realm => Data.Realm;

		public EnumIntSourceEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
