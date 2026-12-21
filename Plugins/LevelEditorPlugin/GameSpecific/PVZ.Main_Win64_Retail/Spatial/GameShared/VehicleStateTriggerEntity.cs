using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "VehicleStateTriggerEntityData")]
	public class VehicleStateTriggerEntity : TriggerEntity
	{
		public new dynamic Data => data;

		public VehicleStateTriggerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

