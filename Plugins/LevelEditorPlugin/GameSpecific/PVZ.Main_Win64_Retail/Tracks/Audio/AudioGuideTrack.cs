using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "AudioGuideTrackData")]
	public class AudioGuideTrack : GuideTrack
	{
		public new dynamic Data => data;
		public override string DisplayName => "AudioGuideTrack";

		public AudioGuideTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

