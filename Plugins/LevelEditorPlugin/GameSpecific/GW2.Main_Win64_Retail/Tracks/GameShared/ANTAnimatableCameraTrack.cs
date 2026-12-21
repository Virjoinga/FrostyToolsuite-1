using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ANTAnimatableCameraTrackData")]
	public class ANTAnimatableCameraTrack : PhysicalCameraTrack
	{
		public new dynamic Data => data;
		public override string DisplayName => "ANTAnimatableCameraTrack";

		public ANTAnimatableCameraTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

