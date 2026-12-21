using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PA2LookAtTrackData")]
	public class PA2LookAtTrack : TimelineTrack
	{
		public new dynamic Data => data;
		public override string DisplayName => "PA2LookAtTrack";

		public PA2LookAtTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

