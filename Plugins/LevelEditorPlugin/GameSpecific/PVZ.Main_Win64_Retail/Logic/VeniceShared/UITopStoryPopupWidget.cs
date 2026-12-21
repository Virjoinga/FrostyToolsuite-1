using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UITopStoryPopupWidgetData")]
	public class UITopStoryPopupWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UITopStoryPopupWidget";

		public UITopStoryPopupWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

