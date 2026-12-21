using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "DebugBuffComponentData")]
	public class DebugBuffComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "DebugBuffComponent";

		public DebugBuffComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

