using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UITimerFlashTextTickerWidgetData")]
	public class UITimerFlashTextTickerWidget : UITickerWidget
	{
		public new dynamic Data => data;
		public override string DisplayName => "UITimerFlashTextTickerWidget";

		public UITimerFlashTextTickerWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

