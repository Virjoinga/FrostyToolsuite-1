using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIJavelinIndicatorWidgetData")]
	public class UIJavelinIndicatorWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIJavelinIndicatorWidget";

		public UIJavelinIndicatorWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

