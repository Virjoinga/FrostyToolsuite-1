using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UISpectatorScoreBarWidgetData")]
	public class UISpectatorScoreBarWidget : UISpectatorWidget
	{
		public new dynamic Data => data;
		public override string DisplayName => "UISpectatorScoreBarWidget";

		public UISpectatorScoreBarWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

