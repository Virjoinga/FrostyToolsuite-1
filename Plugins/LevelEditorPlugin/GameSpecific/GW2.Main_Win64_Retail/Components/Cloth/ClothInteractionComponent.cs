using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ClothInteractionComponentData")]
	public class ClothInteractionComponent : Component
	{
		public new dynamic Data => data;
		public override string DisplayName => "ClothInteractionComponent";

		public ClothInteractionComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

