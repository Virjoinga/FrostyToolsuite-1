using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UIBattledashAutoListWidgetData")]
	public class UIBattledashAutoListWidget : BFUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIBattledashAutoListWidget";

		public UIBattledashAutoListWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

