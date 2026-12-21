using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIChestRewardEntityData")]
	public class UIChestRewardEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIChestReward";

		public UIChestRewardEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

