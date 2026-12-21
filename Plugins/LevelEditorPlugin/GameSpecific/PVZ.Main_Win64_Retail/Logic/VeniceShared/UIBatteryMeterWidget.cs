using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIBatteryMeterWidgetData")]
	public class UIBatteryMeterWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIBatteryMeterWidget";

		public UIBatteryMeterWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

