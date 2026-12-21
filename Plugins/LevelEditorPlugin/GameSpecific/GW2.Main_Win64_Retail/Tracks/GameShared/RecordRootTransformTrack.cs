using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "RecordRootTransformTrackData")]
	public class RecordRootTransformTrack : RecordTrackChildren
	{
		public new dynamic Data => data;
		public override string DisplayName => "RecordRootTransformTrack";

		public RecordRootTransformTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

