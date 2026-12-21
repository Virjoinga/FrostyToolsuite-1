using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIMainMenuCommerceWidgetData")]
	public class UIMainMenuCommerceWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIMainMenuCommerceWidget";

		public UIMainMenuCommerceWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

