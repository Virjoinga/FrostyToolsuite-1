using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIListRowLabelWidgetData")]
	public class UIListRowLabelWidget : UIListRow
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIListRowLabelWidget";

		public UIListRowLabelWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

