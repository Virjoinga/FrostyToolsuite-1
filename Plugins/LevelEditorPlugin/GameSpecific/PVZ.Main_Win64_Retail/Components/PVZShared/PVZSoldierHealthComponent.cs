using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PVZSoldierHealthComponentData")]
	public class PVZSoldierHealthComponent : SoldierHealthComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZSoldierHealthComponent";

		public PVZSoldierHealthComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

