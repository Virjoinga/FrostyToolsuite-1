using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIUnlockRequirementWidgetData")]
	public class UIUnlockRequirementWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIUnlockRequirementWidget";

		public UIUnlockRequirementWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

