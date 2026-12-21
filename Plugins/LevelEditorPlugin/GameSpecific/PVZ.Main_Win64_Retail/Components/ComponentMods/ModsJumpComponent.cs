using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ModsJumpComponentData")]
	public class ModsJumpComponent : ModsComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ModsJumpComponent";

		public ModsJumpComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

