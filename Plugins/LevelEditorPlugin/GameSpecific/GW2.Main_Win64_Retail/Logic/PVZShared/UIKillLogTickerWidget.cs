using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIKillLogTickerWidgetData")]
	public class UIKillLogTickerWidget : UITickerWidget
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIKillLogTickerWidget";

		public UIKillLogTickerWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

