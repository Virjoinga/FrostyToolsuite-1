using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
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

