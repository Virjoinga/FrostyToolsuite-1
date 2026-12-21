using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIEventLogWidgetData")]
	public class UIEventLogWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIEventLogWidget";

		public UIEventLogWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

