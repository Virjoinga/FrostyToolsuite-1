using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIHudBackgroundWidgetData")]
	public class UIHudBackgroundWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIHudBackgroundWidget";

		public UIHudBackgroundWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

