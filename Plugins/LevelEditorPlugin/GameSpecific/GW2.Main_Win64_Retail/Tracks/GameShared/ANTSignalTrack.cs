using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ANTSignalTrackData")]
	public class ANTSignalTrack : LinkTrack
	{
		public new dynamic Data => data;
		public override string DisplayName => "ANTSignalTrack";

		public ANTSignalTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

