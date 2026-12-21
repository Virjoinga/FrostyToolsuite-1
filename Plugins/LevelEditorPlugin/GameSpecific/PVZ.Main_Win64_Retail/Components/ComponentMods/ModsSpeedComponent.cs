using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ModsSpeedComponentData")]
	public class ModsSpeedComponent : ModsComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ModsSpeedComponent";

		public ModsSpeedComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

