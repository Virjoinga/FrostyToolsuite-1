using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIMenuHintWidgetData")]
	public class UIMenuHintWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIMenuHintWidget";

		public UIMenuHintWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

