using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "EdgeDetectComponentData")]
	public class EdgeDetectComponent : VisualEnvironmentComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "EdgeDetectComponent";

		public EdgeDetectComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

