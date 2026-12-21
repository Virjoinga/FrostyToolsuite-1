using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIObjectTagWidgetData")]
	public class UIObjectTagWidget : PVZUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIObjectTagWidget";

		public UIObjectTagWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

