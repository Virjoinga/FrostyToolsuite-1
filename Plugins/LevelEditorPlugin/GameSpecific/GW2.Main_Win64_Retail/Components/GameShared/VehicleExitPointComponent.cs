using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "VehicleExitPointComponentData")]
	public class VehicleExitPointComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "VehicleExitPointComponent";

		public VehicleExitPointComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

