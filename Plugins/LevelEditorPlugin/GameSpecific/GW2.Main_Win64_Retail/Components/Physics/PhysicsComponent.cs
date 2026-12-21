using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PhysicsComponentData")]
	public class PhysicsComponent : Component
	{
		public new dynamic Data => data;
		public override string DisplayName => "PhysicsComponent";

		public PhysicsComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

