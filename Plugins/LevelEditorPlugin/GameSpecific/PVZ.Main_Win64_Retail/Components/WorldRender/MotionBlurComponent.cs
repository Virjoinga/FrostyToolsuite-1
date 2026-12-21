using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "MotionBlurComponentData")]
	public class MotionBlurComponent : VisualEnvironmentComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "MotionBlurComponent";

		public MotionBlurComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

