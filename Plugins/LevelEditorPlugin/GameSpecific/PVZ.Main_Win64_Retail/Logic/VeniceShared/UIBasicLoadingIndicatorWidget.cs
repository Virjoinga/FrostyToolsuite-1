using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIBasicLoadingIndicatorWidgetData")]
	public class UIBasicLoadingIndicatorWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIBasicLoadingIndicatorWidget";

		public UIBasicLoadingIndicatorWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

