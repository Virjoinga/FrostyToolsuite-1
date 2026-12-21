using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIMainMenuTopStoryWidgetData")]
	public class UIMainMenuTopStoryWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIMainMenuTopStoryWidget";

		public UIMainMenuTopStoryWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

