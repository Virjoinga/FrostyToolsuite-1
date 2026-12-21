using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIPerformanceTestWidgetData")]
	public class UIPerformanceTestWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIPerformanceTestWidget";

		public UIPerformanceTestWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

