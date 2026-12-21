using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UISquadBarWidgetData")]
	public class UISquadBarWidget : UIProgressionBarWidget
	{
		public new dynamic Data => data;
		public override string DisplayName => "UISquadBarWidget";

		public UISquadBarWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

