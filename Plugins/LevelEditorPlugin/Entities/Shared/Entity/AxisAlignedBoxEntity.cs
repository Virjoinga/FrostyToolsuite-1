using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "AxisAlignedBoxEntityData")]
	public class AxisAlignedBoxEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "AxisAlignedBox";
		public override dynamic Realm => Data.Realm;

		public AxisAlignedBoxEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
