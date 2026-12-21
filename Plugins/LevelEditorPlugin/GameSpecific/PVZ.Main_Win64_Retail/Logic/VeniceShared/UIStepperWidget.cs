using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIStepperWidgetData")]
	public class UIStepperWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIStepperWidget";

		public UIStepperWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

