using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "IntTrackData")]
	public class IntTrack : PropertyTrackBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "IntTrack";

		public IntTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

