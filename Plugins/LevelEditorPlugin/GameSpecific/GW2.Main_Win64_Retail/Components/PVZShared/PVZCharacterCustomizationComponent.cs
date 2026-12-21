using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZCharacterCustomizationComponentData")]
	public class PVZCharacterCustomizationComponent : CharacterCustomizationComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZCharacterCustomizationComponent";

		public PVZCharacterCustomizationComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

