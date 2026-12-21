using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "AimAssistNodeComponentData")]
	public class AimAssistNodeComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "AimAssistNodeComponent";

		public AimAssistNodeComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

