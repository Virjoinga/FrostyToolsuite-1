using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ANTAnimatableCameraTransformLayerData")]
	public class ANTAnimatableCameraTransformLayer : TransformLayer
	{
		public new dynamic Data => data;
		public override string DisplayName => "ANTAnimatableCameraTransformLayer";

		public ANTAnimatableCameraTransformLayer(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

