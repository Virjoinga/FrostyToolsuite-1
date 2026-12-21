using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UITickerMessageWidgetData")]
	public class UITickerMessageWidget : PVZUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UITickerMessageWidget";

		public UITickerMessageWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

