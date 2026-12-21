using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIGameModeEventWidgetData")]
	public class UIGameModeEventWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIGameModeEventWidget";

		public UIGameModeEventWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

