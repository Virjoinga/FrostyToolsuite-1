using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "TriggerEventEntityData")]
	public class TriggerEventEntity : TriggerEntity
	{
		public new dynamic Data => data;

		public TriggerEventEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

