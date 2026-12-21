using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "VehicleAntAnimatableComponentData")]
	public class VehicleAntAnimatableComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "VehicleAntAnimatableComponent";

		public VehicleAntAnimatableComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

