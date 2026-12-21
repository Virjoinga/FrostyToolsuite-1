using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZCharacterCustomPhysicsMotionComponentData")]
	public class PVZCharacterCustomPhysicsMotionComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZCharacterCustomPhysicsMotionComponent";

		public PVZCharacterCustomPhysicsMotionComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

