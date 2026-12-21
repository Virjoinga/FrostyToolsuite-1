using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "VehicleAntAnimatableComponentData")]
	public class VehicleAntAnimatableComponent : LodAntAnimatableComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "VehicleAntAnimatableComponent";

		public VehicleAntAnimatableComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

