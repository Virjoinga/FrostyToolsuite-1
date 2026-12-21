using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CharacterLookAtTriggerEntityData")]
	public class CharacterLookAtTriggerEntity : TriggerEventEntity
	{
		public new dynamic Data => data;

		public CharacterLookAtTriggerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

