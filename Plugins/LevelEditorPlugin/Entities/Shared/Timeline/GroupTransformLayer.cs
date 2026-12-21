using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "GroupTransformLayerData")]
	public class GroupTransformLayer : TransformLayer
	{
		public new dynamic Data => data;
		public override string DisplayName => "GroupTransformLayer";

		public GroupTransformLayer(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

