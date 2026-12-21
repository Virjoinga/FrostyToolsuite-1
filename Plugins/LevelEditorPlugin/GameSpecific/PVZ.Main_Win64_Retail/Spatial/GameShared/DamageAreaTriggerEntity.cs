using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "DamageAreaTriggerEntityData")]
	public class DamageAreaTriggerEntity : TriggerEntity
	{
		public new dynamic Data => data;

		public DamageAreaTriggerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

