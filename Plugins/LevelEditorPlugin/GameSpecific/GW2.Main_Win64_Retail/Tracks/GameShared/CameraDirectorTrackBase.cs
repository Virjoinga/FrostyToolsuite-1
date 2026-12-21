using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CameraDirectorTrackBaseData")]
	public class CameraDirectorTrackBase : TimelineTrack
	{
		public new dynamic Data => data;
		public override string DisplayName => "CameraDirectorTrackBase";

		public CameraDirectorTrackBase(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

