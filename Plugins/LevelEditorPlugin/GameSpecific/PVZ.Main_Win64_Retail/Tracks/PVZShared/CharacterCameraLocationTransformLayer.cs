using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "CharacterCameraLocationTransformLayerData")]
	public class CharacterCameraLocationTransformLayer : TransformLayer
	{
		public new dynamic Data => data;
		public override string DisplayName => "CharacterCameraLocationTransformLayer";

		public CharacterCameraLocationTransformLayer(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

