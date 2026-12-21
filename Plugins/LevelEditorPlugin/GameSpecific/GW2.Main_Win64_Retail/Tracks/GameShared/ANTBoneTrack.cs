using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ANTBoneTrackData")]
	public class ANTBoneTrack : LayeredTransformTrack
	{
		public new dynamic Data => data;
		public override string DisplayName => "ANTBoneTrack";

		public ANTBoneTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

