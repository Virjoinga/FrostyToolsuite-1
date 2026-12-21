using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PathFollowingComponentData")]
	public class PathFollowingComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PathFollowingComponent";

		public PathFollowingComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

