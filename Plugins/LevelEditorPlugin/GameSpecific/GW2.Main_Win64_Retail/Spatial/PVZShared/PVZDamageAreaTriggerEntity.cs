using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZDamageAreaTriggerEntityData")]
	public class PVZDamageAreaTriggerEntity : DamageAreaTriggerEntity
	{
		public new dynamic Data => data;

		public PVZDamageAreaTriggerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

