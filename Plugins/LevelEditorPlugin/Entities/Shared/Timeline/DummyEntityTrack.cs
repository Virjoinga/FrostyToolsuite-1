using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "DummyEntityTrackData")]
	public class DummyEntityTrack : EntityTrackBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "DummyEntityTrack";

		public DummyEntityTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

