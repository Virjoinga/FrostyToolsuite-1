using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ModsCloakComponentData")]
	public class ModsCloakComponent : ModsComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ModsCloakComponent";

		public ModsCloakComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

