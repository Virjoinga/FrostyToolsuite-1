using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "AntAnimatableComponentData")]
	public class AntAnimatableComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "AntAnimatableComponent";

		public AntAnimatableComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

