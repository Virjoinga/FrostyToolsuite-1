using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CharacterInputDrivenCameraComponentData")]
	public class CharacterInputDrivenCameraComponent : CharacterCameraComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "CharacterInputDrivenCameraComponent";

		public CharacterInputDrivenCameraComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

