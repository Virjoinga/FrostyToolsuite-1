using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PhysicalCameraTrackData")]
	public class PhysicalCameraTrack : CameraTrackBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "PhysicalCameraTrack";

		public PhysicalCameraTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

