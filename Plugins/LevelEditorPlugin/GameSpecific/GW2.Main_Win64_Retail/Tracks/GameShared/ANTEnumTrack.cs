using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ANTEnumTrackData")]
	public class ANTEnumTrack : PropertyTrackBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "ANTEnumTrack";

		public ANTEnumTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

