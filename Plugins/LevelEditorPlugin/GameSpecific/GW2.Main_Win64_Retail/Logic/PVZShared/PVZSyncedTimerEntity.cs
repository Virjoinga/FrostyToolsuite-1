using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZSyncedTimerEntityData")]
	public class PVZSyncedTimerEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZSyncedTimer";

		public PVZSyncedTimerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

