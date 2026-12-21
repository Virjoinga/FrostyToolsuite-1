using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "LookAtTriggerEntityData")]
	public class LookAtTriggerEntity : CharacterLookAtTriggerEntity
	{
		public new dynamic Data => data;

		public LookAtTriggerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

