using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIWeaponAccessoryInfoWidgetData")]
	public class UIWeaponAccessoryInfoWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIWeaponAccessoryInfoWidget";

		public UIWeaponAccessoryInfoWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

