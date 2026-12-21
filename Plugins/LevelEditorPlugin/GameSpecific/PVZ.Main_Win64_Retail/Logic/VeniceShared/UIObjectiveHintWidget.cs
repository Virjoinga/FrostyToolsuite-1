using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIObjectiveHintWidgetData")]
	public class UIObjectiveHintWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIObjectiveHintWidget";

		public UIObjectiveHintWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

