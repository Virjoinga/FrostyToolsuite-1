using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UICommanderVehicleWidgetData")]
	public class UICommanderVehicleWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UICommanderVehicleWidget";

		public UICommanderVehicleWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

