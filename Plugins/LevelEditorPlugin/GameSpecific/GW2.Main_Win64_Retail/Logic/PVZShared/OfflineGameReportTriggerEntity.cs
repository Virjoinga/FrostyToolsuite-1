using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "OfflineGameReportTriggerEntityData")]
	public class OfflineGameReportTriggerEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "OfflineGameReportTrigger";

		public OfflineGameReportTriggerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

