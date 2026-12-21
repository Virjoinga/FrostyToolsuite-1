using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ModsAccumulateTriggerComponentData")]
	public class ModsAccumulateTriggerComponent : ModsSignalTriggerComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ModsAccumulateTriggerComponent";

		public ModsAccumulateTriggerComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

