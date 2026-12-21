using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIMinimapUAVWidgetData")]
	public class UIMinimapUAVWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIMinimapUAVWidget";

		public UIMinimapUAVWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

