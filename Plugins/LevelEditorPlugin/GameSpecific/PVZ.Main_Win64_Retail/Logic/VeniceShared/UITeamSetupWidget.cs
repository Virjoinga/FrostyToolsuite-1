using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UITeamSetupWidgetData")]
	public class UITeamSetupWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UITeamSetupWidget";

		public UITeamSetupWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

