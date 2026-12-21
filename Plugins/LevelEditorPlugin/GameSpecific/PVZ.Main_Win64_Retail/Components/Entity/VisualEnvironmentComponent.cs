using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "VisualEnvironmentComponentData")]
	public class VisualEnvironmentComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "VisualEnvironmentComponent";

		public VisualEnvironmentComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

