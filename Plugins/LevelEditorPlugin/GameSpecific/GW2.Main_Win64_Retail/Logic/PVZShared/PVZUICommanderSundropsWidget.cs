using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZUICommanderSundropsWidgetData")]
	public class PVZUICommanderSundropsWidget : UILegacyWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZUICommanderSundropsWidget";

		public PVZUICommanderSundropsWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

