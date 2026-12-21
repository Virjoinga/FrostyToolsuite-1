using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CharacterMasterPhysicsComponentData")]
	public class CharacterMasterPhysicsComponent : ControllablePhysicsComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "CharacterMasterPhysicsComponent";

		public CharacterMasterPhysicsComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

