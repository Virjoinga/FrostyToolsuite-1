using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZUIMinimapIconsWidgetData")]
	public class PVZUIMinimapIconsWidget : UIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZUIMinimapIconsWidget";

		public PVZUIMinimapIconsWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

