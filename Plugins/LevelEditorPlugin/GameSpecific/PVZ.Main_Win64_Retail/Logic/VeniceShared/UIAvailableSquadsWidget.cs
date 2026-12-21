using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIAvailableSquadsWidgetData")]
	public class UIAvailableSquadsWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIAvailableSquadsWidget";

		public UIAvailableSquadsWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

