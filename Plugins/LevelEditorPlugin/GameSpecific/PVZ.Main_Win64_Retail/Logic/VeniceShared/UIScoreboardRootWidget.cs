using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIScoreboardRootWidgetData")]
	public class UIScoreboardRootWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIScoreboardRootWidget";

		public UIScoreboardRootWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

