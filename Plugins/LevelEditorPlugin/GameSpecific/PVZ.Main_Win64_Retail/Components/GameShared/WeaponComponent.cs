using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "WeaponComponentData")]
	public class WeaponComponent : BoneComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "WeaponComponent";

		public WeaponComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

