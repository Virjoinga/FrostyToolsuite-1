using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "AIAwarenessComponentData")]
	public class AIAwarenessComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "AIAwarenessComponent";

		public AIAwarenessComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

