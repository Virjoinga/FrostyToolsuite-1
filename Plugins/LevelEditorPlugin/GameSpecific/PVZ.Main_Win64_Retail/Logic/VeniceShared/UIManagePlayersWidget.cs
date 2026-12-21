using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIManagePlayersWidgetData")]
	public class UIManagePlayersWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIManagePlayersWidget";

		public UIManagePlayersWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

