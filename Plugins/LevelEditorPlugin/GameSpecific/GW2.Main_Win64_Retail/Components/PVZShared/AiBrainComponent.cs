using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "AiBrainComponentData")]
	public class AiBrainComponent : BaseAIComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "AiBrainComponent";

		public AiBrainComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

