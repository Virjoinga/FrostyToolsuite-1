using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIReceiveDamageIndicatorWidgetData")]
	public class UIReceiveDamageIndicatorWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIReceiveDamageIndicatorWidget";

		public UIReceiveDamageIndicatorWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

