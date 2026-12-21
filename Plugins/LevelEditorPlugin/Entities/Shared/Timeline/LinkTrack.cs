using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "LinkTrackData")]
	public class LinkTrack : SchematicPinTrack
	{
		public new dynamic Data => data;
		public override string DisplayName => "LinkTrack";

		public LinkTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

