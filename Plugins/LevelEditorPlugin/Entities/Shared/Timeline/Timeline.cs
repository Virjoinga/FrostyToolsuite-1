using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "TimelineData")]
	public class Timeline : TimelineTrack
	{
		public new dynamic Data => data;
		public override string DisplayName => "Timeline";

		public Timeline(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

