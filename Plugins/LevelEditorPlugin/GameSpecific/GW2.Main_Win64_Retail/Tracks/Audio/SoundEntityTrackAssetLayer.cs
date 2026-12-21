using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SoundEntityTrackAssetLayerData")]
	public class SoundEntityTrackAssetLayer : SoundEntityTrackLayer
	{
		public new dynamic Data => data;
		public override string DisplayName => "SoundEntityTrackAssetLayer";

		public SoundEntityTrackAssetLayer(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

