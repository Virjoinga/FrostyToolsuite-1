using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "DestructionPartComponentData")]
	public class DestructionPartComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "DestructionPartComponent";

		public DestructionPartComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

