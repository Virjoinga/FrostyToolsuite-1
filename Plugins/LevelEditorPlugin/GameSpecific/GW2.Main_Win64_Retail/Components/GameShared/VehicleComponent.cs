using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "VehicleComponentData")]
	public class VehicleComponent : ChassisComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "VehicleComponent";

		public VehicleComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

