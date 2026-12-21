using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "AnimationTurretRotationComponentData")]
	public class AnimationTurretRotationComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "AnimationTurretRotationComponent";

		public AnimationTurretRotationComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

