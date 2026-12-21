using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ClothComponentData")]
	public class ClothComponent : Component
	{
		public new dynamic Data => data;
		public override string DisplayName => "ClothComponent";

		public ClothComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

