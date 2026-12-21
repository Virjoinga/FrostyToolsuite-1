using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UINuiSkeletonFeedbackWidgetData")]
	public class UINuiSkeletonFeedbackWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UINuiSkeletonFeedbackWidget";

		public UINuiSkeletonFeedbackWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

