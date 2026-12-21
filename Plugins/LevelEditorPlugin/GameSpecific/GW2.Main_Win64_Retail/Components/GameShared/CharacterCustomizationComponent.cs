using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CharacterCustomizationComponentData")]
	public class CharacterCustomizationComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "CharacterCustomizationComponent";

		public CharacterCustomizationComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

