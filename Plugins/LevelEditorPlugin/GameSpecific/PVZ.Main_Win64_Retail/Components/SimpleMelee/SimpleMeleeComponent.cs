using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SimpleMeleeComponentData")]
	public class SimpleMeleeComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "SimpleMeleeComponent";

		public SimpleMeleeComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

