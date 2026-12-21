using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "GroundAttachTransformLayerData")]
	public class GroundAttachTransformLayer : TransformLayer
	{
		public new dynamic Data => data;
		public override string DisplayName => "GroundAttachTransformLayer";

		public GroundAttachTransformLayer(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

