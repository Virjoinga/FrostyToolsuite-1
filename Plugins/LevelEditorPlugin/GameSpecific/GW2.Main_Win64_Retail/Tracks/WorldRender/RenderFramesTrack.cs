using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "RenderFramesTrackData")]
	public class RenderFramesTrack : TimelineTrack
	{
		public new dynamic Data => data;
		public override string DisplayName => "RenderFramesTrack";

		public RenderFramesTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

