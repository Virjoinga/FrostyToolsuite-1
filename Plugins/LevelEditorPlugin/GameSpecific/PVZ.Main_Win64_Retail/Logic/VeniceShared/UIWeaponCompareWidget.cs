using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIWeaponCompareWidgetData")]
	public class UIWeaponCompareWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIWeaponCompareWidget";

		public UIWeaponCompareWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

