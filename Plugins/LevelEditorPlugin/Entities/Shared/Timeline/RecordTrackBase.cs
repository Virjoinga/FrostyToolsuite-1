using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "RecordTrackBaseData")]
	public class RecordTrackBase : LinkTrack
	{
		public new dynamic Data => data;
		public override string DisplayName => "RecordTrackBase";

		public RecordTrackBase(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

