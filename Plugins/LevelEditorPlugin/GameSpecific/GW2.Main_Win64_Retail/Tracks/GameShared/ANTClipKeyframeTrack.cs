using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ANTClipKeyframeTrackData")]
	public class ANTClipKeyframeTrack : TimelineTrack
	{
		public new dynamic Data => data;
		public override string DisplayName => "ANTClipKeyframeTrack";

		public ANTClipKeyframeTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

