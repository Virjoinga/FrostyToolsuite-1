using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "AttachTransformLayerData")]
	public class AttachTransformLayer : TransformLayer
	{
		public new dynamic Data => data;
		public override string DisplayName => "AttachTransformLayer";

		public AttachTransformLayer(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

