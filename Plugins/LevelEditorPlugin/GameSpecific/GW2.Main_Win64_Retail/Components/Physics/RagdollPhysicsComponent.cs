using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "RagdollPhysicsComponentData")]
	public class RagdollPhysicsComponent : PhysicsComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "RagdollPhysicsComponent";

		public RagdollPhysicsComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

