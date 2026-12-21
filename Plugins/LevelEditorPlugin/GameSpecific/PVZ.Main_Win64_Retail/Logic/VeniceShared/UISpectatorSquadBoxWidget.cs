using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UISpectatorSquadBoxWidgetData")]
	public class UISpectatorSquadBoxWidget : UIHighlightWidget
	{
		public new dynamic Data => data;
		public override string DisplayName => "UISpectatorSquadBoxWidget";

		public UISpectatorSquadBoxWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

