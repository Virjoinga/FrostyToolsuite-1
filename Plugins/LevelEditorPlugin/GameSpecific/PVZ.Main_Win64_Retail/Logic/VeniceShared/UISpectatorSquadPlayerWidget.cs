using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UISpectatorSquadPlayerWidgetData")]
	public class UISpectatorSquadPlayerWidget : UIHighlightWidget
	{
		public new dynamic Data => data;
		public override string DisplayName => "UISpectatorSquadPlayerWidget";

		public UISpectatorSquadPlayerWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

