using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZCharacterFlyingComponentData")]
	public class PVZCharacterFlyingComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZCharacterFlyingComponent";

		public PVZCharacterFlyingComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

