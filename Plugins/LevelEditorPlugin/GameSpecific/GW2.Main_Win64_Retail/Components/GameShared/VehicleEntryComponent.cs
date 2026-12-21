using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "VehicleEntryComponentData")]
	public class VehicleEntryComponent : PlayerEntryComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "VehicleEntryComponent";

		public VehicleEntryComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

