using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "RadialDamageWeaponComponentData")]
	public class RadialDamageWeaponComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "RadialDamageWeaponComponent";

		public RadialDamageWeaponComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

