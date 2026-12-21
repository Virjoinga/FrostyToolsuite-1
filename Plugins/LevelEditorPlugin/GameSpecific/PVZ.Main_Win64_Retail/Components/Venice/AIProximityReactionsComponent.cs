using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "AIProximityReactionsComponentData")]
	public class AIProximityReactionsComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "AIProximityReactionsComponent";

		public AIProximityReactionsComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

