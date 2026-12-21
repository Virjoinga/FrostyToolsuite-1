using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ANTBoolTrackData")]
	public class ANTBoolTrack : BoolTrack
	{
		public new dynamic Data => data;
		public override string DisplayName => "ANTBoolTrack";

		public ANTBoolTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

