using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UISpectatorSelectorBarWidgetData")]
	public class UISpectatorSelectorBarWidget : UISpectatorWidget
	{
		public new dynamic Data => data;
		public override string DisplayName => "UISpectatorSelectorBarWidget";

		public UISpectatorSelectorBarWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

