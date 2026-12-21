using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UICompassWidgetData")]
	public class UICompassWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UICompassWidget";

		public UICompassWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

