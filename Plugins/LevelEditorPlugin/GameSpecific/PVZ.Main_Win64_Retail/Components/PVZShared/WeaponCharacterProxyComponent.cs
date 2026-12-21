using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "WeaponCharacterProxyComponentData")]
	public class WeaponCharacterProxyComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "WeaponCharacterProxyComponent";

		public WeaponCharacterProxyComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

