using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIWeaponSelectorSlotDisplayData")]
	public class UIWeaponSelectorSlotDisplay : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIWeaponSelectorSlotDisplay";

		public UIWeaponSelectorSlotDisplay(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

