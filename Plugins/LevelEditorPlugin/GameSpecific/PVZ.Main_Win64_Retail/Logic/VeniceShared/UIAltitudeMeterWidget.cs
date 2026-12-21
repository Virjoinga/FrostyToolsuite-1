using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIAltitudeMeterWidgetData")]
	public class UIAltitudeMeterWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIAltitudeMeterWidget";

		public UIAltitudeMeterWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

