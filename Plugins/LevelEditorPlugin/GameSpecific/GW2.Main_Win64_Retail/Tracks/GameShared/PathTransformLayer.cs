using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PathTransformLayerData")]
	public class PathTransformLayer : TransformLayer
	{
		public new dynamic Data => data;
		public override string DisplayName => "PathTransformLayer";

		public PathTransformLayer(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

