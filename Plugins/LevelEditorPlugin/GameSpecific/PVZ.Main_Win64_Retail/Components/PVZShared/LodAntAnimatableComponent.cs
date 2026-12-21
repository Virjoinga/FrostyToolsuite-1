using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "LodAntAnimatableComponentData")]
	public class LodAntAnimatableComponent : AntAnimatableComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "LodAntAnimatableComponent";

		public LodAntAnimatableComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

