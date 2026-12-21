using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIDiscSwapBackgroundWidgetData")]
	public class UIDiscSwapBackgroundWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIDiscSwapBackgroundWidget";

		public UIDiscSwapBackgroundWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

