using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "WaypointTriggerEntityData")]
	public class WaypointTriggerEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "WaypointTrigger";
		public override dynamic Realm => Data.Realm;

		public WaypointTriggerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

