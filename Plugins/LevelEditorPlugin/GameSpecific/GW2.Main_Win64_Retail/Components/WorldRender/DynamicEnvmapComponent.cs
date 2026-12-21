using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "DynamicEnvmapComponentData")]
	public class DynamicEnvmapComponent : VisualEnvironmentComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "DynamicEnvmapComponent";

		public DynamicEnvmapComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

