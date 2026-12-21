using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UICustomizeVehiclesTabBarWidgetData")]
	public class UICustomizeVehiclesTabBarWidget : UITabBarWidget
	{
		public new dynamic Data => data;
		public override string DisplayName => "UICustomizeVehiclesTabBarWidget";

		public UICustomizeVehiclesTabBarWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

