using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "AIActorComponentData")]
	public class AIActorComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "AIActorComponent";

		public AIActorComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

