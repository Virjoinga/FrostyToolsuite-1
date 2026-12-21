using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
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

