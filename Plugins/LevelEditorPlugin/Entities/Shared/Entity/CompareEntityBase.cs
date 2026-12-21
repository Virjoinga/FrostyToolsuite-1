using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "CompareEntityBaseData")]
	public class CompareEntityBase : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "CompareEntityBase";
		public override dynamic Realm => Data.Realm;

		public CompareEntityBase(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
