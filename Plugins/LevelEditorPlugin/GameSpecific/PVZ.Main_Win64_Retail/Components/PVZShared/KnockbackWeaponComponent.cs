using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "KnockbackWeaponComponentData")]
	public class KnockbackWeaponComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "KnockbackWeaponComponent";

		public KnockbackWeaponComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

