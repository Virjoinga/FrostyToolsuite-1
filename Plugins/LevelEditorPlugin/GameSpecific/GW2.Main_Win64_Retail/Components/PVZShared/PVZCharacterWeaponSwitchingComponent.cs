using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZCharacterWeaponSwitchingComponentData")]
	public class PVZCharacterWeaponSwitchingComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZCharacterWeaponSwitchingComponent";

		public PVZCharacterWeaponSwitchingComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

