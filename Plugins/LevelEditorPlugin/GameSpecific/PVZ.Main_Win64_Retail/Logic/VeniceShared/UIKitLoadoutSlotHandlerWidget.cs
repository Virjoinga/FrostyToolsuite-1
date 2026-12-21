using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIKitLoadoutSlotHandlerWidgetData")]
	public class UIKitLoadoutSlotHandlerWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIKitLoadoutSlotHandlerWidget";

		public UIKitLoadoutSlotHandlerWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

