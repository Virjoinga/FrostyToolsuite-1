using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SoldierWeaponsComponentData")]
	public class SoldierWeaponsComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "SoldierWeaponsComponent";

		public SoldierWeaponsComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

