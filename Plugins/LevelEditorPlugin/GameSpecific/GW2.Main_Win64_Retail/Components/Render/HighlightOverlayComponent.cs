using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "HighlightOverlayComponentData")]
	public class HighlightOverlayComponent : VisualEnvironmentComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "HighlightOverlayComponent";

		public HighlightOverlayComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

