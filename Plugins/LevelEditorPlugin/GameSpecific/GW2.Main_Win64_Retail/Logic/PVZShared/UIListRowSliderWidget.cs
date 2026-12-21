using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIListRowSliderWidgetData")]
	public class UIListRowSliderWidget : UIListRowLabelWidget
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIListRowSliderWidget";

		public UIListRowSliderWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

