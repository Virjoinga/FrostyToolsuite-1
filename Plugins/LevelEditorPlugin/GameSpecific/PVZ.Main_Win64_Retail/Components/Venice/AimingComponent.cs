using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "AimingComponentData")]
	public class AimingComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "AimingComponent";

		public AimingComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

