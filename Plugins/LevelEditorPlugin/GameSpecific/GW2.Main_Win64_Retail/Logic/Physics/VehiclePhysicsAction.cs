using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "VehiclePhysicsActionData")]
	public class VehiclePhysicsAction : PhysicsAction
	{
		public new dynamic Data => data;
		public override string DisplayName => "VehiclePhysicsAction";

		public VehiclePhysicsAction(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

