using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "GuideTrackData")]
	public class GuideTrack : TimelineTrack
	{
		public new dynamic Data => data;
		public override string DisplayName => "GuideTrack";

		public GuideTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

