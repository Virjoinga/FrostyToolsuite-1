using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "BreakableControllerComponentData")]
	public class BreakableControllerComponent : DestructionControllerComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "BreakableControllerComponent";

		public BreakableControllerComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

