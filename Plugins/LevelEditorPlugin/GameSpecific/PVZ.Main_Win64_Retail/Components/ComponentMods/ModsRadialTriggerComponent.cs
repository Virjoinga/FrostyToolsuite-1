using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ModsRadialTriggerComponentData")]
	public class ModsRadialTriggerComponent : ModsSignalTriggerComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ModsRadialTriggerComponent";

		public ModsRadialTriggerComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

