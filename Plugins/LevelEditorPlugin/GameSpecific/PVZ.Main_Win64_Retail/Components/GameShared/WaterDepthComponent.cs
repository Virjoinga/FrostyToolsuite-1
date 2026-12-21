using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "WaterDepthComponentData")]
	public class WaterDepthComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "WaterDepthComponent";

		public WaterDepthComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

