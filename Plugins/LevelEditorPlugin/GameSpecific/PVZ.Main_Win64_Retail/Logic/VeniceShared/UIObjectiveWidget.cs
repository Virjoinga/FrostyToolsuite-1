using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIObjectiveWidgetData")]
	public class UIObjectiveWidget : UIObjectiveWidgetBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIObjectiveWidget";

		public UIObjectiveWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

