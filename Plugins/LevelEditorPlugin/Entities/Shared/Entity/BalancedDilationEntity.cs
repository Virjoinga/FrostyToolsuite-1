using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true)]
	[EntityBinding(DataType = "BalancedDilationEntityData")]
	public class BalancedDilationEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "BalancedDilation";
		public override dynamic Realm => Data.Realm;

		public BalancedDilationEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
