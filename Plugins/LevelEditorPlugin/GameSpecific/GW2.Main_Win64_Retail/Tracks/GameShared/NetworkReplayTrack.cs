using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "NetworkReplayTrackData")]
	public class NetworkReplayTrack : RecordTrackBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "NetworkReplayTrack";

		public NetworkReplayTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

