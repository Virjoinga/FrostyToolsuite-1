using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UICustomizeItemListWidgetData")]
	public class UICustomizeItemListWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UICustomizeItemListWidget";

		public UICustomizeItemListWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

