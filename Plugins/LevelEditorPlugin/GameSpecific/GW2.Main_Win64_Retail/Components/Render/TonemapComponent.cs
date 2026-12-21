using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "TonemapComponentData")]
	public class TonemapComponent : VisualEnvironmentComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "TonemapComponent";

		public TonemapComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

