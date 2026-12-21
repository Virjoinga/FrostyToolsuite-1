using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "CompareEnumEntityData")]
	public class CompareEnumEntity : ImpliedEnumTypeLogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "CompareEnum";
		public override dynamic Realm => Data.Realm;

		public CompareEnumEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
