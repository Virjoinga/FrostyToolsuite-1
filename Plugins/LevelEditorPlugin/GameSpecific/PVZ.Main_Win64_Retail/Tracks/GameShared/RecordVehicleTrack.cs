using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "RecordVehicleTrackData")]
	public class RecordVehicleTrack : RecordTrackBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "RecordVehicleTrack";

		public RecordVehicleTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

