using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "CombatAreaTriggerEntityData")]
	public class CombatAreaTriggerEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public CombatAreaTriggerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

