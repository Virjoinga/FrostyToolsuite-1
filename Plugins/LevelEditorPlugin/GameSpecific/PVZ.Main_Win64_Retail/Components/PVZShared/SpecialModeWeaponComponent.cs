using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SpecialModeWeaponComponentData")]
	public class SpecialModeWeaponComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "SpecialModeWeaponComponent";

		public SpecialModeWeaponComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

