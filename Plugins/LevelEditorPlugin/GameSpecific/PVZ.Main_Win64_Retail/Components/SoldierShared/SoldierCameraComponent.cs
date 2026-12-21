using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SoldierCameraComponentData")]
	public class SoldierCameraComponent : CharacterCameraComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "SoldierCameraComponent";

		public SoldierCameraComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

