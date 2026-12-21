using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIDebugWidgetData")]
	public class UIDebugWidget : UIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIDebugWidget";

		public UIDebugWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

