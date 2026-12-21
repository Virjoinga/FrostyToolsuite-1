using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ModsActivatorComponentData")]
	public class ModsActivatorComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ModsActivatorComponent";

		public ModsActivatorComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

