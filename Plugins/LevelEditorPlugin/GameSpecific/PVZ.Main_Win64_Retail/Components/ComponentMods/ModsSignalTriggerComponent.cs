using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ModsSignalTriggerComponentData")]
	public class ModsSignalTriggerComponent : ImpartOnProjectileComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ModsSignalTriggerComponent";

		public ModsSignalTriggerComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

