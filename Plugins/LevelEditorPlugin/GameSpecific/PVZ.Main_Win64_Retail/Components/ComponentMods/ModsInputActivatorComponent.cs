using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ModsInputActivatorComponentData")]
	public class ModsInputActivatorComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ModsInputActivatorComponent";

		public ModsInputActivatorComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

