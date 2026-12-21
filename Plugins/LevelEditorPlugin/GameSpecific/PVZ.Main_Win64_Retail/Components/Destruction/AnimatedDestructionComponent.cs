using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "AnimatedDestructionComponentData")]
	public class AnimatedDestructionComponent : AntAnimatableComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "AnimatedDestructionComponent";

		public AnimatedDestructionComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

