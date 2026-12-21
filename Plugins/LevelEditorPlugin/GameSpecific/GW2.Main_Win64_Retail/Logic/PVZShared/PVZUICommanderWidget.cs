using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZUICommanderWidgetData")]
	public class PVZUICommanderWidget : UILegacyWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZUICommanderWidget";

		public PVZUICommanderWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

