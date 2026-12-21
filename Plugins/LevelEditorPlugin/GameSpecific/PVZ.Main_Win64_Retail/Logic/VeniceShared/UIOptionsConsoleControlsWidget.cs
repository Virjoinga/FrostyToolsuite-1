using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIOptionsConsoleControlsWidgetData")]
	public class UIOptionsConsoleControlsWidget : UIOptionsListWidget
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIOptionsConsoleControlsWidget";

		public UIOptionsConsoleControlsWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

