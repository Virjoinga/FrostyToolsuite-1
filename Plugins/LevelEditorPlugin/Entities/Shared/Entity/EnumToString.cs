using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "EnumToStringData")]
	public class EnumToString : ImpliedEnumTypeLogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "EnumToString";
		public override dynamic Realm => Data.Realm;

		public EnumToString(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
