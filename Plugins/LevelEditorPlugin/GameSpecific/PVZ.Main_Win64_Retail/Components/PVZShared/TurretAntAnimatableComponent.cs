using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "TurretAntAnimatableComponentData")]
	public class TurretAntAnimatableComponent : LodAntAnimatableComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "TurretAntAnimatableComponent";

		public TurretAntAnimatableComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

