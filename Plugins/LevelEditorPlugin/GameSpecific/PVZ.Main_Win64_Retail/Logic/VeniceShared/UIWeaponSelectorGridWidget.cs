using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIWeaponSelectorGridWidgetData")]
	public class UIWeaponSelectorGridWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIWeaponSelectorGridWidget";

		public UIWeaponSelectorGridWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

