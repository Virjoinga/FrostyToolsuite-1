using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ModsAnimSpeedComponentData")]
	public class ModsAnimSpeedComponent : ModsComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ModsAnimSpeedComponent";

		public ModsAnimSpeedComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

