using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "DestructionControllerComponentData")]
	public class DestructionControllerComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "DestructionControllerComponent";

		public DestructionControllerComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

