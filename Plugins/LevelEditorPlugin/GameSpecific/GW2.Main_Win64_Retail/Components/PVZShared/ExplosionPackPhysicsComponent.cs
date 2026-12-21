using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ExplosionPackPhysicsComponentData")]
	public class ExplosionPackPhysicsComponent : GamePhysicsComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ExplosionPackPhysicsComponent";

		public ExplosionPackPhysicsComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

