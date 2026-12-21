using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UITitanScoringInfoWidgetData")]
	public class UITitanScoringInfoWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UITitanScoringInfoWidget";

		public UITitanScoringInfoWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

