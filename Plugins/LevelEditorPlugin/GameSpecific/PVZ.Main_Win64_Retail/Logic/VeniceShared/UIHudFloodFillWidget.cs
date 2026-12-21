using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIHudFloodFillWidgetData")]
	public class UIHudFloodFillWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIHudFloodFillWidget";

		public UIHudFloodFillWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

