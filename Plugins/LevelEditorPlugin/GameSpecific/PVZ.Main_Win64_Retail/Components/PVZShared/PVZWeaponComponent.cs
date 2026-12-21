using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PVZWeaponComponentData")]
	public class PVZWeaponComponent : WeaponComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZWeaponComponent";

		public PVZWeaponComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

