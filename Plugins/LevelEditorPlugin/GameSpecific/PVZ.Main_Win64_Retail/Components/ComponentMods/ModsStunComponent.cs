using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ModsStunComponentData")]
	public class ModsStunComponent : ModsInputRestrictionComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ModsStunComponent";

		public ModsStunComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

