using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "DeathAreaTriggerEntityData")]
	public class DeathAreaTriggerEntity : TriggerEntity
	{
		public new dynamic Data => data;

		public DeathAreaTriggerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

