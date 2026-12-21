using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ANTFloatTrackData")]
	public class ANTFloatTrack : FloatTrack
	{
		public new dynamic Data => data;
		public override string DisplayName => "ANTFloatTrack";

		public ANTFloatTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

