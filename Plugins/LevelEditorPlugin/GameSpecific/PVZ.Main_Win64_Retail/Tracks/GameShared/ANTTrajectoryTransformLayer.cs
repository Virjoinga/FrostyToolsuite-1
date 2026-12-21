using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ANTTrajectoryTransformLayerData")]
	public class ANTTrajectoryTransformLayer : TransformLayer
	{
		public new dynamic Data => data;
		public override string DisplayName => "ANTTrajectoryTransformLayer";

		public ANTTrajectoryTransformLayer(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

