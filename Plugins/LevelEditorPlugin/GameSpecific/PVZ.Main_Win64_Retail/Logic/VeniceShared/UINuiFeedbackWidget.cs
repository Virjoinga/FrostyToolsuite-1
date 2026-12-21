using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UINuiFeedbackWidgetData")]
	public class UINuiFeedbackWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UINuiFeedbackWidget";

		public UINuiFeedbackWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

