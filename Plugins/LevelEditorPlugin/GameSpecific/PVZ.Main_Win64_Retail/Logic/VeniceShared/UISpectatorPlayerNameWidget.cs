using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UISpectatorPlayerNameWidgetData")]
	public class UISpectatorPlayerNameWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UISpectatorPlayerNameWidget";

		public UISpectatorPlayerNameWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

