using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "AIBehaviourTriggerEntityData")]
	public class AIBehaviourTriggerEntity : AreaTriggerEntity
	{
		public new dynamic Data => data;

		public AIBehaviourTriggerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

