using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIMinimapVisualWidgetData")]
	public class UIMinimapVisualWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIMinimapVisualWidget";

		public UIMinimapVisualWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

