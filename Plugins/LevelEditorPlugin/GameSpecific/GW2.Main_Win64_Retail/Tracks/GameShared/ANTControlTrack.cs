using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ANTControlTrackData")]
	public class ANTControlTrack : LinkTrack
	{
		public new dynamic Data => data;
		public override string DisplayName => "ANTControlTrack";

		public ANTControlTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

