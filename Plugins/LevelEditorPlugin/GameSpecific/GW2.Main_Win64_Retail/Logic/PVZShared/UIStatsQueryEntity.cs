using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "UIStatsQueryEntityData")]
	public class UIStatsQueryEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "UIStatsQuery";

		public UIStatsQueryEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

