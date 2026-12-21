using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "TurretUpgradeComponentData")]
	public class TurretUpgradeComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "TurretUpgradeComponent";

		public TurretUpgradeComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

