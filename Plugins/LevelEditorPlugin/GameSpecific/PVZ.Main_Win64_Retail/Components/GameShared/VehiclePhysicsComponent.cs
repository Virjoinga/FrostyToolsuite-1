using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "VehiclePhysicsComponentData")]
	public class VehiclePhysicsComponent : ControllablePhysicsComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "VehiclePhysicsComponent";

		public VehiclePhysicsComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

