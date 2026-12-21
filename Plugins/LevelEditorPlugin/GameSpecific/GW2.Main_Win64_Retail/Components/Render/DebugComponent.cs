using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "DebugComponentData")]
	public class DebugComponent : VisualEnvironmentComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "DebugComponent";

		public DebugComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

