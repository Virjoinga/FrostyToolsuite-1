using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIVehicleLoadoutSlotWidgetData")]
	public class UIVehicleLoadoutSlotWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIVehicleLoadoutSlotWidget";

		public UIVehicleLoadoutSlotWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

