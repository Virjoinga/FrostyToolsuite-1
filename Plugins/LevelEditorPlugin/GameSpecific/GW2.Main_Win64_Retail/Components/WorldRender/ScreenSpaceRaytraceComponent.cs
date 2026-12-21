using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ScreenSpaceRaytraceComponentData")]
	public class ScreenSpaceRaytraceComponent : VisualEnvironmentComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ScreenSpaceRaytraceComponent";

		public ScreenSpaceRaytraceComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

