using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "GameplayCameraTrackData")]
	public class GameplayCameraTrack : CameraTrackBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "GameplayCameraTrack";

		public GameplayCameraTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

