using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "WeaponZeroingComponentData")]
	public class WeaponZeroingComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "WeaponZeroingComponent";

		public WeaponZeroingComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

