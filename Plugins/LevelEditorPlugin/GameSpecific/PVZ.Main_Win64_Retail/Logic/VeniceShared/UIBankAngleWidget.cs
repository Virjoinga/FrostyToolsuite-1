using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIBankAngleWidgetData")]
	public class UIBankAngleWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIBankAngleWidget";

		public UIBankAngleWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

