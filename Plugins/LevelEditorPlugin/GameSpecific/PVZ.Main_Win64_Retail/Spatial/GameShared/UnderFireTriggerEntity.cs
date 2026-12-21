using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "UnderFireTriggerEntityData")]
	public class UnderFireTriggerEntity : TriggerEntity
	{
		public new dynamic Data => data;

		public UnderFireTriggerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

