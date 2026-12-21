using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIBattlepackOpeningWidgetData")]
	public class UIBattlepackOpeningWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIBattlepackOpeningWidget";

		public UIBattlepackOpeningWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

