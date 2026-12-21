using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIUnlockAssetObjectiveEntityData")]
	public class UIUnlockAssetObjectiveEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIUnlockAssetObjective";

		public UIUnlockAssetObjectiveEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

