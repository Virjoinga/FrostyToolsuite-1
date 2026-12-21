using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIBattledashWidgetData")]
	public class UIBattledashWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIBattledashWidget";

		public UIBattledashWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

