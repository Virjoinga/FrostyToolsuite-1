using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZCharacterRollingComponentData")]
	public class PVZCharacterRollingComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZCharacterRollingComponent";

		public PVZCharacterRollingComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

