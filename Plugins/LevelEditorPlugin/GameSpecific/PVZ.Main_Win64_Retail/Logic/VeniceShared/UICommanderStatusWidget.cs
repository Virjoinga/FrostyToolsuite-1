using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UICommanderStatusWidgetData")]
	public class UICommanderStatusWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UICommanderStatusWidget";

		public UICommanderStatusWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

