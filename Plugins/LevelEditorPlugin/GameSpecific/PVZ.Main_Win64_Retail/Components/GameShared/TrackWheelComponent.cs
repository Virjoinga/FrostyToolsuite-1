using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "TrackWheelComponentData")]
	public class TrackWheelComponent : WheelComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "TrackWheelComponent";

		public TrackWheelComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

