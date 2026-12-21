using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ANTIntTrackData")]
	public class ANTIntTrack : IntTrack
	{
		public new dynamic Data => data;
		public override string DisplayName => "ANTIntTrack";

		public ANTIntTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

