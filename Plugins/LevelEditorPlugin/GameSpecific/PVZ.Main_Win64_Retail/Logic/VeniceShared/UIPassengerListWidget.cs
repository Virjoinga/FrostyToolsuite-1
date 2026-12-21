using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIPassengerListWidgetData")]
	public class UIPassengerListWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIPassengerListWidget";

		public UIPassengerListWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

