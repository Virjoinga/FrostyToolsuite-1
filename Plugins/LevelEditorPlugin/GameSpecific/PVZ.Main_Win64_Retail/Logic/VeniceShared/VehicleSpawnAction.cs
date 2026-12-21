using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "VehicleSpawnActionData")]
	public class VehicleSpawnAction : CommanderActionBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "VehicleSpawnAction";

		public VehicleSpawnAction(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

