using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UISpectatorPlayerInfoWidgetData")]
	public class UISpectatorPlayerInfoWidget : UISpectatorWidget
	{
		public new dynamic Data => data;
		public override string DisplayName => "UISpectatorPlayerInfoWidget";

		public UISpectatorPlayerInfoWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

