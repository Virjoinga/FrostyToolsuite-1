using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIDeployButtonWidgetData")]
	public class UIDeployButtonWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIDeployButtonWidget";

		public UIDeployButtonWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

