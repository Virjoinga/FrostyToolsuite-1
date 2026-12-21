using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "EntityOwnerPlayerComponentData")]
	public class EntityOwnerPlayerComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "EntityOwnerPlayerComponent";

		public EntityOwnerPlayerComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

