using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "CombatActionTriggerEntityData")]
	public class CombatActionTriggerEntity : TriggerEntity
	{
		public new dynamic Data => data;

		public CombatActionTriggerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

