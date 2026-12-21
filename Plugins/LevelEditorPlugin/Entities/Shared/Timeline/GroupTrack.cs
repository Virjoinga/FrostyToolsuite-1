using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "GroupTrackData")]
	public class GroupTrack : TimelineTrack
	{
		public new dynamic Data => data;
		public override string DisplayName => "GroupTrack";

		public GroupTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

