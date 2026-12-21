using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "OrbitalCamLayerData")]
	public class OrbitalCamLayer : TransformLayer
	{
		public new dynamic Data => data;
		public override string DisplayName => "OrbitalCamLayer";

		public OrbitalCamLayer(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

