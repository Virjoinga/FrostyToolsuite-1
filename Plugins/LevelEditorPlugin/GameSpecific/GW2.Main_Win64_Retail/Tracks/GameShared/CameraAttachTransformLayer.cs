using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CameraAttachTransformLayerData")]
	public class CameraAttachTransformLayer : TransformLayer
	{
		public new dynamic Data => data;
		public override string DisplayName => "CameraAttachTransformLayer";

		public CameraAttachTransformLayer(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

