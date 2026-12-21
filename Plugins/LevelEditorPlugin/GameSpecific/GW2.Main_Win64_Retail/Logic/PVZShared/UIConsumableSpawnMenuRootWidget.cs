using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIConsumableSpawnMenuRootWidgetData")]
	public class UIConsumableSpawnMenuRootWidget : PVZUIWidgetEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIConsumableSpawnMenuRootWidget";

		public UIConsumableSpawnMenuRootWidget(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

