using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SoundEntityTrackData")]
	public class SoundEntityTrack : GuideTrack
	{
		public new dynamic Data => data;
		public override string DisplayName => "SoundEntityTrack";

		public SoundEntityTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

