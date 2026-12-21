using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "RadialKnockbackWeaponComponentData")]
	public class RadialKnockbackWeaponComponent : RadialDamageWeaponComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "RadialKnockbackWeaponComponent";

		public RadialKnockbackWeaponComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

