using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ANTBlendKeyframeTrackData")]
	public class ANTBlendKeyframeTrack : TimelineTrack
	{
		public new dynamic Data => data;
		public override string DisplayName => "ANTBlendKeyframeTrack";

		public ANTBlendKeyframeTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

