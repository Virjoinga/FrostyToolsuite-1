using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ANTCameraTrackData")]
	public class ANTCameraTrack : EntityTrack
	{
		public new dynamic Data => data;
		public override string DisplayName => "ANTCameraTrack";

		public ANTCameraTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

