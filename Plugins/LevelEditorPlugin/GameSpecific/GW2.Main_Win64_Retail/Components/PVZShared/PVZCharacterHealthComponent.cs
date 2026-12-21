using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZCharacterHealthComponentData")]
	public class PVZCharacterHealthComponent : CharacterHealthComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZCharacterHealthComponent";

		public PVZCharacterHealthComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

