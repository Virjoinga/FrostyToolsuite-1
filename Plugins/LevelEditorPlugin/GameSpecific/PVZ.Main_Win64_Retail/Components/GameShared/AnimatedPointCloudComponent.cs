using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "AnimatedPointCloudComponentData")]
	public class AnimatedPointCloudComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "AnimatedPointCloudComponent";

		public AnimatedPointCloudComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

