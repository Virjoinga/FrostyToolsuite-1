using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIRevivalScreenWidgetData")]
	public class UIRevivalScreenWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIRevivalScreenWidget";

		public UIRevivalScreenWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

