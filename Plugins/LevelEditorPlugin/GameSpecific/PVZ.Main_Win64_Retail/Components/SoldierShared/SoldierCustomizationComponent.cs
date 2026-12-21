using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SoldierCustomizationComponentData")]
	public class SoldierCustomizationComponent : CharacterCustomizationComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "SoldierCustomizationComponent";

		public SoldierCustomizationComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

