using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIListRowToggleWidgetData")]
	public class UIListRowToggleWidget : UIListRow
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIListRowToggleWidget";

		public UIListRowToggleWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

