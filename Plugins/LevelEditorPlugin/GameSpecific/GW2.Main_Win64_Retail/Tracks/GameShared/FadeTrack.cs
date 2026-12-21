using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "FadeTrackData")]
	public class FadeTrack : TimelineTrack
	{
		public new dynamic Data => data;
		public override string DisplayName => "FadeTrack";

		public FadeTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

