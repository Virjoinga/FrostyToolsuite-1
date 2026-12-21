using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "DelayTriggerEntityData")]
	public class DelayTriggerEntity : TriggerEventEntity
	{
		public new dynamic Data => data;

		public DelayTriggerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

