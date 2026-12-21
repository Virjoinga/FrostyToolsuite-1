using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIConsumableSpawnMenuWidgetData")]
	public class UIConsumableSpawnMenuWidget : PVZUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIConsumableSpawnMenuWidget";

		public UIConsumableSpawnMenuWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

