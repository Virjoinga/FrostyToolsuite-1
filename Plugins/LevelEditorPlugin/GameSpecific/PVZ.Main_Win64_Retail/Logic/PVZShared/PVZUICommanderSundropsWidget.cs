using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PVZUICommanderSundropsWidgetData")]
	public class PVZUICommanderSundropsWidget : UIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZUICommanderSundropsWidget";

		public PVZUICommanderSundropsWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

