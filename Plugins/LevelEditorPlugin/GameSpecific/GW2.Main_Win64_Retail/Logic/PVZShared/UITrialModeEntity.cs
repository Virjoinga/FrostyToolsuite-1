using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UITrialModeEntityData")]
	public class UITrialModeEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UITrialMode";

		public UITrialModeEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

