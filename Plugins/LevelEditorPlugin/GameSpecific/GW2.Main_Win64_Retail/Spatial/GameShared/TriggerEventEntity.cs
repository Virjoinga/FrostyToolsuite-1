using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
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

