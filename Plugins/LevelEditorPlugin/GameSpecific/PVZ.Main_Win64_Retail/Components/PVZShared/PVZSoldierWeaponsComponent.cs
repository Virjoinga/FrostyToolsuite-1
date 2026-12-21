using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PVZSoldierWeaponsComponentData")]
	public class PVZSoldierWeaponsComponent : SoldierWeaponsComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZSoldierWeaponsComponent";

		public PVZSoldierWeaponsComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

