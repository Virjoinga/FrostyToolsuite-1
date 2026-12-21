using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UICommanderMinimapIconsWidgetData")]
	public class UICommanderMinimapIconsWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UICommanderMinimapIconsWidget";

		public UICommanderMinimapIconsWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

