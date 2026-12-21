using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "VehicleHealthComponentData")]
	public class VehicleHealthComponent : ControllableHealthComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "VehicleHealthComponent";

		public VehicleHealthComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

