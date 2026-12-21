using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIBattledashRootWidgetData")]
	public class UIBattledashRootWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIBattledashRootWidget";

		public UIBattledashRootWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

