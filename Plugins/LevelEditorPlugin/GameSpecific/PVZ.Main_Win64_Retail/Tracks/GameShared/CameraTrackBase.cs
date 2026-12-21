using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "CameraTrackBaseData")]
	public class CameraTrackBase : TimelineTrack
	{
		public new dynamic Data => data;
		public override string DisplayName => "CameraTrackBase";

		public CameraTrackBase(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

