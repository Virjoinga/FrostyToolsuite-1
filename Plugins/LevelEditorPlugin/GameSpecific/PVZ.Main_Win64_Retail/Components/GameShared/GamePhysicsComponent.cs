using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "GamePhysicsComponentData")]
	public class GamePhysicsComponent : PhysicsComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "GamePhysicsComponent";

		public GamePhysicsComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

