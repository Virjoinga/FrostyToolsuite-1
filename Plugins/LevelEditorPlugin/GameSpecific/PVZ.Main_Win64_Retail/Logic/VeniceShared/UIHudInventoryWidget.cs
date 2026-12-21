using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIHudInventoryWidgetData")]
	public class UIHudInventoryWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIHudInventoryWidget";

		public UIHudInventoryWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

