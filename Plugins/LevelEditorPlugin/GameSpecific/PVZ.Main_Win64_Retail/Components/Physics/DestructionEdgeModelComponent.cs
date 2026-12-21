using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "DestructionEdgeModelComponentData")]
	public class DestructionEdgeModelComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "DestructionEdgeModelComponent";

		public DestructionEdgeModelComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

