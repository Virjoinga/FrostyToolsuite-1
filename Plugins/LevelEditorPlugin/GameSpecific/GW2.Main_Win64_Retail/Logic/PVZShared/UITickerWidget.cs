using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UITickerWidgetData")]
	public class UITickerWidget : PVZUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UITickerWidget";

		public UITickerWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

