using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIBattledashPlaygroupPageWidgetData")]
	public class UIBattledashPlaygroupPageWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIBattledashPlaygroupPageWidget";

		public UIBattledashPlaygroupPageWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

