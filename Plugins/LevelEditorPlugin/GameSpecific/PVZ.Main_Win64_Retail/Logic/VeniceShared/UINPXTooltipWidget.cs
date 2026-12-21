using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UINPXTooltipWidgetData")]
	public class UINPXTooltipWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UINPXTooltipWidget";

		public UINPXTooltipWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

