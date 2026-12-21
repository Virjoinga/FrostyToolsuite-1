using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "HordeAntAnimatableComponentData")]
	public class HordeAntAnimatableComponent : LodAntAnimatableComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "HordeAntAnimatableComponent";

		public HordeAntAnimatableComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

