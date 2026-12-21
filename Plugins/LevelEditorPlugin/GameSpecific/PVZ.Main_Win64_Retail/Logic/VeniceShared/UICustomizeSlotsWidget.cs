using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UICustomizeSlotsWidgetData")]
	public class UICustomizeSlotsWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UICustomizeSlotsWidget";

		public UICustomizeSlotsWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

