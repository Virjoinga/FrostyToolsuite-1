using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UINuiSpeechFeedbackWidgetData")]
	public class UINuiSpeechFeedbackWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UINuiSpeechFeedbackWidget";

		public UINuiSpeechFeedbackWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

