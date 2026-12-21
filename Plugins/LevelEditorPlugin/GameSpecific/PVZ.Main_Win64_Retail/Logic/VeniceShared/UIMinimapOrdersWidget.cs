using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIMinimapOrdersWidgetData")]
	public class UIMinimapOrdersWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIMinimapOrdersWidget";

		public UIMinimapOrdersWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

