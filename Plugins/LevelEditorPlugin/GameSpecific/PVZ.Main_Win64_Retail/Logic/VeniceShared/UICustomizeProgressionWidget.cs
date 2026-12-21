using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UICustomizeProgressionWidgetData")]
	public class UICustomizeProgressionWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UICustomizeProgressionWidget";

		public UICustomizeProgressionWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

