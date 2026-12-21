using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PVZSoldierCustomizationComponentData")]
	public class PVZSoldierCustomizationComponent : SoldierCustomizationComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZSoldierCustomizationComponent";

		public PVZSoldierCustomizationComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

