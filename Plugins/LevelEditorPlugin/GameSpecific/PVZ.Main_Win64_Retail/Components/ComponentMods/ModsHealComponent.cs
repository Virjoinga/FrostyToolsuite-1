using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ModsHealComponentData")]
	public class ModsHealComponent : ModsComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ModsHealComponent";

		public ModsHealComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

