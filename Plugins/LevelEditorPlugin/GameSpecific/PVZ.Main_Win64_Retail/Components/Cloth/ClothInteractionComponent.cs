using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ClothInteractionComponentData")]
	public class ClothInteractionComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ClothInteractionComponent";

		public ClothInteractionComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

