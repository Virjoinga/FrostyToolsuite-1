using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UICommoRoseWidgetData")]
	public class UICommoRoseWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UICommoRoseWidget";

		public UICommoRoseWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

