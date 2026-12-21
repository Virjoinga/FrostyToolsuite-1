using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SoundEntityTrackParameterLayerData")]
	public class SoundEntityTrackParameterLayer : SoundEntityTrackLayer
	{
		public new dynamic Data => data;
		public override string DisplayName => "SoundEntityTrackParameterLayer";

		public SoundEntityTrackParameterLayer(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

