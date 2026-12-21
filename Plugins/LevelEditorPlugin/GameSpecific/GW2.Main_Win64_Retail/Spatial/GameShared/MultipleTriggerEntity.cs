using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "MultipleTriggerEntityData")]
	public class MultipleTriggerEntity : TriggerEventEntity
	{
		public new dynamic Data => data;

		public MultipleTriggerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

