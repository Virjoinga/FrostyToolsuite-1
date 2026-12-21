using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "CameraComponentData")]
	public class CameraComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "CameraComponent";

		public CameraComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

