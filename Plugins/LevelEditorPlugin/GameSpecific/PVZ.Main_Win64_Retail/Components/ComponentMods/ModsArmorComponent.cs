using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ModsArmorComponentData")]
	public class ModsArmorComponent : ModsComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ModsArmorComponent";

		public ModsArmorComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

