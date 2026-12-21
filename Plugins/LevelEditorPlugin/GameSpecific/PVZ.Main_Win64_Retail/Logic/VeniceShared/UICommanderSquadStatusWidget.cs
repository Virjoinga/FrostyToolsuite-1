using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UICommanderSquadStatusWidgetData")]
	public class UICommanderSquadStatusWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UICommanderSquadStatusWidget";

		public UICommanderSquadStatusWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

