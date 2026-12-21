using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UISpectatorViewInputWidgetData")]
	public class UISpectatorViewInputWidget : UISpectatorWidget
	{
		public new dynamic Data => data;
		public override string DisplayName => "UISpectatorViewInputWidget";

		public UISpectatorViewInputWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

