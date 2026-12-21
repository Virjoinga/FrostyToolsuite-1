using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UISpectatorSoldierStatusWidgetData")]
	public class UISpectatorSoldierStatusWidget : UISoldierStatusWidget
	{
		public new dynamic Data => data;
		public override string DisplayName => "UISpectatorSoldierStatusWidget";

		public UISpectatorSoldierStatusWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

