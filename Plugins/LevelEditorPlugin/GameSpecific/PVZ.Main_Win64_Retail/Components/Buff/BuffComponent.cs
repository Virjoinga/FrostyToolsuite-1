using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "BuffComponentData")]
	public class BuffComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "BuffComponent";

		public BuffComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

