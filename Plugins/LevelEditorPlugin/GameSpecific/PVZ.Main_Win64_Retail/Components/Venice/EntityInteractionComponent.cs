using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "EntityInteractionComponentData")]
	public class EntityInteractionComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "EntityInteractionComponent";

		public EntityInteractionComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

