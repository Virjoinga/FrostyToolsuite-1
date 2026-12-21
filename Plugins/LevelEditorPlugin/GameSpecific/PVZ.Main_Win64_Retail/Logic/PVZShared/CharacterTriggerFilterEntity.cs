using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "CharacterTriggerFilterEntityData")]
	public class CharacterTriggerFilterEntity : TriggerFilterEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "CharacterTriggerFilter";

		public CharacterTriggerFilterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

