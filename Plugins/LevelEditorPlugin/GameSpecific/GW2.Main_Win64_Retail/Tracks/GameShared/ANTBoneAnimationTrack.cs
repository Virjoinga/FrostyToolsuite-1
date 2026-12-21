using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ANTBoneAnimationTrackData")]
	public class ANTBoneAnimationTrack : TimelineTrack
	{
		public new dynamic Data => data;
		public override string DisplayName => "ANTBoneAnimationTrack";

		public ANTBoneAnimationTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

