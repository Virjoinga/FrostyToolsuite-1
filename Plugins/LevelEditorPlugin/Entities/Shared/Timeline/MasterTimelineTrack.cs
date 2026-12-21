using LevelEditorPlugin.Library;
namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true)]
	[EntityBinding(DataType = "MasterTimelineTrackData")]
	public class MasterTimelineTrack : TimelineTrack
	{
		public new dynamic Data => data;
		public override string DisplayName => "MasterTimelineTrack";

		public MasterTimelineTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
