using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "BaseAIComponentData")]
	public class BaseAIComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "BaseAIComponent";

		public BaseAIComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

