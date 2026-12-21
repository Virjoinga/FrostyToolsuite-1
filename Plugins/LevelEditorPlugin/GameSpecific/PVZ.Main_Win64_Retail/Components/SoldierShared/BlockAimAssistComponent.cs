using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "BlockAimAssistComponentData")]
	public class BlockAimAssistComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "BlockAimAssistComponent";

		public BlockAimAssistComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

