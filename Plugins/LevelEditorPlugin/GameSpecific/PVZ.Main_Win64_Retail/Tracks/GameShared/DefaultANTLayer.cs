using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "DefaultANTLayerData")]
	public class DefaultANTLayer : ANTLayer
	{
		public new dynamic Data => data;
		public override string DisplayName => "DefaultANTLayer";

		public DefaultANTLayer(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

