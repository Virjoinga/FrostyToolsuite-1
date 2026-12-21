using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SoundEntityTrackLayerData")]
	public class SoundEntityTrackLayer : TimelineTrack
	{
		public new dynamic Data => data;
		public override string DisplayName => "SoundEntityTrackLayer";

		public SoundEntityTrackLayer(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

