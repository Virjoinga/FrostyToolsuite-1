using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SoundEntityTrackTransformLayerData")]
	public class SoundEntityTrackTransformLayer : LayeredTransformTrack
	{
		public new dynamic Data => data;
		public override string DisplayName => "SoundEntityTrackTransformLayer";

		public SoundEntityTrackTransformLayer(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

