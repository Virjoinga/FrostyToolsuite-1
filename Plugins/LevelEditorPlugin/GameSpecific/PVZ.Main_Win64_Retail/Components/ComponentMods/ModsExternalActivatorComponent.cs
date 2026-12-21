using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ModsExternalActivatorComponentData")]
	public class ModsExternalActivatorComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ModsExternalActivatorComponent";

		public ModsExternalActivatorComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

