using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ModsExtraDamageComponentData")]
	public class ModsExtraDamageComponent : ModsComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ModsExtraDamageComponent";

		public ModsExtraDamageComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

