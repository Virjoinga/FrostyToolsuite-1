using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIPopupWidgetData")]
	public class UIPopupWidget : PVZUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIPopupWidget";

		public UIPopupWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

