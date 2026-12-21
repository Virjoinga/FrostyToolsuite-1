using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIKitLoadoutSlotWidgetData")]
	public class UIKitLoadoutSlotWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIKitLoadoutSlotWidget";

		public UIKitLoadoutSlotWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

