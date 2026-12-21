using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIHighlightWidgetData")]
	public class UIHighlightWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIHighlightWidget";

		public UIHighlightWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

