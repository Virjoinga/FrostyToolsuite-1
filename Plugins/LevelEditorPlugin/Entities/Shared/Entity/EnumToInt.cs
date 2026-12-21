using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "EnumToIntData")]
	public class EnumToInt : ImpliedEnumTypeLogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "EnumToInt";
		public override dynamic Realm => Data.Realm;

		public EnumToInt(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
