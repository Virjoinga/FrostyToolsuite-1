using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "CameraTrackData")]
	public class CameraTrack : CameraTrackBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "CameraTrack";

		public CameraTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

