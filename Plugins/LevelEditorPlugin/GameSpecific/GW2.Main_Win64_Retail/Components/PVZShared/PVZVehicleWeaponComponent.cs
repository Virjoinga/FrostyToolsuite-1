using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZVehicleWeaponComponentData")]
	public class PVZVehicleWeaponComponent : WeaponComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZVehicleWeaponComponent";

		public PVZVehicleWeaponComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

