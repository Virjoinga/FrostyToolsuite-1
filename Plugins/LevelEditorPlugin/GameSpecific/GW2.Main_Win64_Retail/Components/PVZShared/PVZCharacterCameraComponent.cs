using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZCharacterCameraComponentData")]
	public class PVZCharacterCameraComponent : CharacterCameraComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZCharacterCameraComponent";

		public PVZCharacterCameraComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

