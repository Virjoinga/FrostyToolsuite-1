using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIVehicleCompassWidgetData")]
	public class UIVehicleCompassWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIVehicleCompassWidget";

		public UIVehicleCompassWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

