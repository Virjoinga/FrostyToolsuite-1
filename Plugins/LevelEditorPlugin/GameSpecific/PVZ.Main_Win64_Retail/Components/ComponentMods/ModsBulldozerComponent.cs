using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ModsBulldozerComponentData")]
	public class ModsBulldozerComponent : ModsComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ModsBulldozerComponent";

		public ModsBulldozerComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

