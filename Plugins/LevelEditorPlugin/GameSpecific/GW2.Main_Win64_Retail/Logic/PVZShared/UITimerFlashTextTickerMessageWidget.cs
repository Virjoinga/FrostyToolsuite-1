using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UITimerFlashTextTickerMessageWidgetData")]
	public class UITimerFlashTextTickerMessageWidget : UITickerMessageWidget
	{
		public new dynamic Data => data;
		public override string DisplayName => "UITimerFlashTextTickerMessageWidget";

		public UITimerFlashTextTickerMessageWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

