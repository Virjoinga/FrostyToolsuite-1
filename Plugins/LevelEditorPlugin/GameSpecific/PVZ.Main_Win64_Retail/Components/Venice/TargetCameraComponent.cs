using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "TargetCameraComponentData")]
	public class TargetCameraComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "TargetCameraComponent";

		public TargetCameraComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

