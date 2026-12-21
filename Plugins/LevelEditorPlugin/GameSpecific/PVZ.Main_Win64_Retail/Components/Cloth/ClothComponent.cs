using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ClothComponentData")]
	public class ClothComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ClothComponent";

		public ClothComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

