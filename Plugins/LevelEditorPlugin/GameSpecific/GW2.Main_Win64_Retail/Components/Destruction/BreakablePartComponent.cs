using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "BreakablePartComponentData")]
	public class BreakablePartComponent : DestructionPartComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "BreakablePartComponent";

		public BreakablePartComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

