using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZVehicleEntryComponentData")]
	public class PVZVehicleEntryComponent : VehicleEntryComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZVehicleEntryComponent";

		public PVZVehicleEntryComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

