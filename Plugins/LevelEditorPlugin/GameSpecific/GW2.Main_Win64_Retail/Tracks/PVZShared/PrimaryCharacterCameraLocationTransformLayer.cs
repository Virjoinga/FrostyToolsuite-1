using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PrimaryCharacterCameraLocationTransformLayerData")]
	public class PrimaryCharacterCameraLocationTransformLayer : TransformLayer
	{
		public new dynamic Data => data;
		public override string DisplayName => "PrimaryCharacterCameraLocationTransformLayer";

		public PrimaryCharacterCameraLocationTransformLayer(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

