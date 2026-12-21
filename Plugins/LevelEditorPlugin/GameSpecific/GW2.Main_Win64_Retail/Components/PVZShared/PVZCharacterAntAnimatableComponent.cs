using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZCharacterAntAnimatableComponentData")]
	public class PVZCharacterAntAnimatableComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZCharacterAntAnimatableComponent";

		public PVZCharacterAntAnimatableComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

