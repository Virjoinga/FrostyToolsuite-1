using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "AwarenessComponentData")]
	public class AwarenessComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "AwarenessComponent";

		public AwarenessComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

