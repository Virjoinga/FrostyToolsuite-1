using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIBattlescreenUIWidgetData")]
	public class UIBattlescreenUIWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIBattlescreenUIWidget";

		public UIBattlescreenUIWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

