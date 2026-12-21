using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIScoreboardWidgetData")]
	public class UIScoreboardWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIScoreboardWidget";

		public UIScoreboardWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

