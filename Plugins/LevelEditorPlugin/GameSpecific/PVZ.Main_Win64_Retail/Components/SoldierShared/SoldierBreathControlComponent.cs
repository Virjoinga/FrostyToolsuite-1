using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SoldierBreathControlComponentData")]
	public class SoldierBreathControlComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "SoldierBreathControlComponent";

		public SoldierBreathControlComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

