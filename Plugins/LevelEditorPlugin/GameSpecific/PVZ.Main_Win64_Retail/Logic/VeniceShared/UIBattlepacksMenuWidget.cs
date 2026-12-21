using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIBattlepacksMenuWidgetData")]
	public class UIBattlepacksMenuWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIBattlepacksMenuWidget";

		public UIBattlepacksMenuWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

