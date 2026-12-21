using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SoundEntityTrackEventLayerData")]
	public class SoundEntityTrackEventLayer : SoundEntityTrackLayer
	{
		public new dynamic Data => data;
		public override string DisplayName => "SoundEntityTrackEventLayer";

		public SoundEntityTrackEventLayer(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

