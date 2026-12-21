using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIEquipmentSwitchWidgetData")]
	public class UIEquipmentSwitchWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIEquipmentSwitchWidget";

		public UIEquipmentSwitchWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

