using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIListRowToggleWithLabelWidgetData")]
	public class UIListRowToggleWithLabelWidget : UIListRowToggleWidget
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIListRowToggleWithLabelWidget";

		public UIListRowToggleWithLabelWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

