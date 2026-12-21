using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "LinkedEntityTrackData")]
	public class LinkedEntityTrack : EntityTrackBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "LinkedEntityTrack";

		public LinkedEntityTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

