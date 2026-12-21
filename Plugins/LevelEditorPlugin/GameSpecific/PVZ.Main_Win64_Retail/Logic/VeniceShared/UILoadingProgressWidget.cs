using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UILoadingProgressWidgetData")]
	public class UILoadingProgressWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UILoadingProgressWidget";

		public UILoadingProgressWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

