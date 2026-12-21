using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "CameraParamsComponentData")]
	public class CameraParamsComponent : VisualEnvironmentComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "CameraParamsComponent";

		public CameraParamsComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

