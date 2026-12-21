using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "RecordEntryInputTrackData")]
	public class RecordEntryInputTrack : RecordTrackChildren
	{
		public new dynamic Data => data;
		public override string DisplayName => "RecordEntryInputTrack";

		public RecordEntryInputTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

