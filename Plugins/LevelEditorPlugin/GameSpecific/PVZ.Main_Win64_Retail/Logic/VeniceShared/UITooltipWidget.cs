using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UITooltipWidgetData")]
	public class UITooltipWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UITooltipWidget";

		public UITooltipWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

