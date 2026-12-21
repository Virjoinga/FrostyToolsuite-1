using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "TerrainPhysicsComponentData")]
	public class TerrainPhysicsComponent : GamePhysicsComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "TerrainPhysicsComponent";

		public TerrainPhysicsComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

