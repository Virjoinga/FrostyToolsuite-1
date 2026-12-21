using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "EnumPropertyGateEntityData")]
	public class EnumPropertyGateEntity : ImpliedEnumTypeLogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "EnumPropertyGate";
		public override dynamic Realm => Data.Realm;

		public EnumPropertyGateEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
