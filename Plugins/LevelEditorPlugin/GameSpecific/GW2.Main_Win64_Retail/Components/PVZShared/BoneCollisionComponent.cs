using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "BoneCollisionComponentData")]
	public class BoneCollisionComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "BoneCollisionComponent";

		public BoneCollisionComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

