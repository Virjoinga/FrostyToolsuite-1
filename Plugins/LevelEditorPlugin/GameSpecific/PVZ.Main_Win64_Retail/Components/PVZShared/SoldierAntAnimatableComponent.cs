using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SoldierAntAnimatableComponentData")]
	public class SoldierAntAnimatableComponent : LodAntAnimatableComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "SoldierAntAnimatableComponent";

		public SoldierAntAnimatableComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

