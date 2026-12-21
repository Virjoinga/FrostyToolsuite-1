using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UISpectatorPlayerBarWidgetData")]
	public class UISpectatorPlayerBarWidget : UISpectatorWidget
	{
		public new dynamic Data => data;
		public override string DisplayName => "UISpectatorPlayerBarWidget";

		public UISpectatorPlayerBarWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

