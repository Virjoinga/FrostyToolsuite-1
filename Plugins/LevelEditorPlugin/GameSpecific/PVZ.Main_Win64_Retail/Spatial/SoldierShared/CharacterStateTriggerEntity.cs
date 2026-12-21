using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "CharacterStateTriggerEntityData")]
	public class CharacterStateTriggerEntity : TriggerEntity
	{
		public new dynamic Data => data;

		public CharacterStateTriggerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

