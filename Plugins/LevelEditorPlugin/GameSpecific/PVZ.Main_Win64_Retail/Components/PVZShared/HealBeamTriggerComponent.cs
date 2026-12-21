using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "HealBeamTriggerComponentData")]
	public class HealBeamTriggerComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "HealBeamTriggerComponent";

		public HealBeamTriggerComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

