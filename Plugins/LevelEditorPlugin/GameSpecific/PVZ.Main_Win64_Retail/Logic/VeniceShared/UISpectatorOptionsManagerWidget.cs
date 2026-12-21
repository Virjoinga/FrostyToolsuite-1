using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UISpectatorOptionsManagerWidgetData")]
	public class UISpectatorOptionsManagerWidget : UIOptionsManagerWidget
	{
		public new dynamic Data => data;
		public override string DisplayName => "UISpectatorOptionsManagerWidget";

		public UISpectatorOptionsManagerWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

