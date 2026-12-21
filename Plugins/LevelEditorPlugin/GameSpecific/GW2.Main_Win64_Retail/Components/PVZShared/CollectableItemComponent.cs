using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CollectableItemComponentData")]
	public class CollectableItemComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "CollectableItemComponent";

		public CollectableItemComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

