using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CameraTrackData")]
	public class CameraTrack : PhysicalCameraTrack
	{
		public new dynamic Data => data;
		public override string DisplayName => "CameraTrack";

		public CameraTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

