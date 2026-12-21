using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIBattledashListBlockWidgetData")]
	public class UIBattledashListBlockWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIBattledashListBlockWidget";

		public UIBattledashListBlockWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

