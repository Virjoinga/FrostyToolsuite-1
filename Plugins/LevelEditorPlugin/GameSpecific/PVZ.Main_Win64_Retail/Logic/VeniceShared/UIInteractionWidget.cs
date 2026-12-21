using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIInteractionWidgetData")]
	public class UIInteractionWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIInteractionWidget";

		public UIInteractionWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

