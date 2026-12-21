using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIKillLogTickerMessageWidgetData")]
	public class UIKillLogTickerMessageWidget : UITickerMessageWidget
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIKillLogTickerMessageWidget";

		public UIKillLogTickerMessageWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

