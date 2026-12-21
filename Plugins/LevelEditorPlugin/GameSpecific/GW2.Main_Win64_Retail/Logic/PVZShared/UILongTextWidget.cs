using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UILongTextWidgetData")]
	public class UILongTextWidget : PVZUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UILongTextWidget";

		public UILongTextWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

