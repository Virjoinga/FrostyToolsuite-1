using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "RecordTrackChildrenData")]
	public class RecordTrackChildren : RecordTrackBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "RecordTrackChildren";

		public RecordTrackChildren(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

