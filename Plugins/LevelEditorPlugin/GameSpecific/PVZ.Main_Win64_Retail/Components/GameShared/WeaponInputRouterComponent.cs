using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "WeaponInputRouterComponentData")]
	public class WeaponInputRouterComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "WeaponInputRouterComponent";

		public WeaponInputRouterComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

