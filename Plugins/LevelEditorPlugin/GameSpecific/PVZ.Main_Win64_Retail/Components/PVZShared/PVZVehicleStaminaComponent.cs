using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PVZVehicleStaminaComponentData")]
	public class PVZVehicleStaminaComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZVehicleStaminaComponent";

		public PVZVehicleStaminaComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

