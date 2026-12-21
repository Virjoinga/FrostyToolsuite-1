using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIPopupRootWidgetData")]
	public class UIPopupRootWidget : PVZUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIPopupRootWidget";

		public UIPopupRootWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

