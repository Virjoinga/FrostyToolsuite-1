using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIBattledashHomeWidgetData")]
	public class UIBattledashHomeWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIBattledashHomeWidget";

		public UIBattledashHomeWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

