using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "VehicleSpawnStateEntityData")]
	public class VehicleSpawnStateEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "VehicleSpawnState";

		public VehicleSpawnStateEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

