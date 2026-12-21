using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PartPhysicsComponentData")]
	public class PartPhysicsComponent : PhysicsComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PartPhysicsComponent";

		public PartPhysicsComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

