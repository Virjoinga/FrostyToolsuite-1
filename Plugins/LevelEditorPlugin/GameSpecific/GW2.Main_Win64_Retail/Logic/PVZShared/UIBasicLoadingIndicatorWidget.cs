using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIBasicLoadingIndicatorWidgetData")]
	public class UIBasicLoadingIndicatorWidget : UIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIBasicLoadingIndicatorWidget";

		public UIBasicLoadingIndicatorWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

