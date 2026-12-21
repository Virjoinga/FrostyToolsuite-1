using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UICommanderPresenceWidgetData")]
	public class UICommanderPresenceWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UICommanderPresenceWidget";

		public UICommanderPresenceWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

