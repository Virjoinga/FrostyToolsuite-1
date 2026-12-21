using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZCharacterPhysicsComponentData")]
	public class PVZCharacterPhysicsComponent : CharacterMasterPhysicsComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZCharacterPhysicsComponent";

		public PVZCharacterPhysicsComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

