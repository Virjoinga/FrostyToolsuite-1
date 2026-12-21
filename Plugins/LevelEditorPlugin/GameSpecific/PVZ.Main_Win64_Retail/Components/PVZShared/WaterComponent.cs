using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "WaterComponentData")]
	public class WaterComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "WaterComponent";

		public WaterComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

