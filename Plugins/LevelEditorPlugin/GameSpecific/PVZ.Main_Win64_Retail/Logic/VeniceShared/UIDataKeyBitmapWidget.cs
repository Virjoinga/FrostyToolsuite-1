using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIDataKeyBitmapWidgetData")]
	public class UIDataKeyBitmapWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIDataKeyBitmapWidget";

		public UIDataKeyBitmapWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

