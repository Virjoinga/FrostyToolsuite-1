using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PoseTrackData")]
	public class PoseTrack : ANTLayer
	{
		public new dynamic Data => data;
		public override string DisplayName => "PoseTrack";

		public PoseTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

