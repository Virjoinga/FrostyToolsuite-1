using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UICommanderBarWidgetData")]
	public class UICommanderBarWidget : UIProgressionBarWidget
	{
		public new dynamic Data => data;
		public override string DisplayName => "UICommanderBarWidget";

		public UICommanderBarWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

