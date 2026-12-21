using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "MovieTrackData")]
	public class MovieTrack : GuideTrack
	{
		public new dynamic Data => data;
		public override string DisplayName => "MovieTrack";

		public MovieTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

