using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CharacterPhysicsComponentData")]
	public class CharacterPhysicsComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "CharacterPhysicsComponent";

		public CharacterPhysicsComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

