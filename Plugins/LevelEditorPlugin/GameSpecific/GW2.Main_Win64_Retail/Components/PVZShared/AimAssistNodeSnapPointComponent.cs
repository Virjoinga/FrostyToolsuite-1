using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "AimAssistNodeSnapPointComponentData")]
	public class AimAssistNodeSnapPointComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "AimAssistNodeSnapPointComponent";

		public AimAssistNodeSnapPointComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

