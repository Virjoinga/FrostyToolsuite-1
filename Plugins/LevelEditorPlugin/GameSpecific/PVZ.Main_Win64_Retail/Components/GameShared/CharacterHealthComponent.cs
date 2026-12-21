using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "CharacterHealthComponentData")]
	public class CharacterHealthComponent : ControllableHealthComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "CharacterHealthComponent";

		public CharacterHealthComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

