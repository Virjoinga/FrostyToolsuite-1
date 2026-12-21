using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "WaterInteractPhysicsComponentData")]
	public class WaterInteractPhysicsComponent : GamePhysicsComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "WaterInteractPhysicsComponent";

		public WaterInteractPhysicsComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

