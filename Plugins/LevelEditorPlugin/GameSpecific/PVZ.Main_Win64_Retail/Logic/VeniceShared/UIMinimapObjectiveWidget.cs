using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIMinimapObjectiveWidgetData")]
	public class UIMinimapObjectiveWidget : UIObjectiveWidgetBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIMinimapObjectiveWidget";

		public UIMinimapObjectiveWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

