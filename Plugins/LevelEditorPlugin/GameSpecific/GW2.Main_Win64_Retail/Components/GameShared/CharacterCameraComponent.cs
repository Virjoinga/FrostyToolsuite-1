using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CharacterCameraComponentData")]
	public class CharacterCameraComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "CharacterCameraComponent";

		public CharacterCameraComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

