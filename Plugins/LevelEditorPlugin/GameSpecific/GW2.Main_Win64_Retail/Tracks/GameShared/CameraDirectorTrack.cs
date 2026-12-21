using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CameraDirectorTrackData")]
	public class CameraDirectorTrack : CameraDirectorTrackBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "CameraDirectorTrack";

		public CameraDirectorTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

