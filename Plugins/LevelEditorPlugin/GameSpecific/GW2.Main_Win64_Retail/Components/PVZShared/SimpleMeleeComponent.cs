using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SimpleMeleeComponentData")]
	public class SimpleMeleeComponent : Component
	{
		public new dynamic Data => data;
		public override string DisplayName => "SimpleMeleeComponent";

		public SimpleMeleeComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

