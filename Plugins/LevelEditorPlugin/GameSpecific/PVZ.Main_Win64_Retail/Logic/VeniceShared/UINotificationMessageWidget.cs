using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UINotificationMessageWidgetData")]
	public class UINotificationMessageWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UINotificationMessageWidget";

		public UINotificationMessageWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

