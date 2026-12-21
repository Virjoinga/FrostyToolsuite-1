using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "StartingLocationTransformLayerData")]
	public class StartingLocationTransformLayer : TransformLayer
	{
		public new dynamic Data => data;
		public override string DisplayName => "StartingLocationTransformLayer";

		public StartingLocationTransformLayer(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

