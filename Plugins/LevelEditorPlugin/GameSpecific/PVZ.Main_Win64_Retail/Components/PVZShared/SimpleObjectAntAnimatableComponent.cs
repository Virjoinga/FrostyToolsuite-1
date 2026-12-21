using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SimpleObjectAntAnimatableComponentData")]
	public class SimpleObjectAntAnimatableComponent : LodAntAnimatableComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "SimpleObjectAntAnimatableComponent";

		public SimpleObjectAntAnimatableComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

