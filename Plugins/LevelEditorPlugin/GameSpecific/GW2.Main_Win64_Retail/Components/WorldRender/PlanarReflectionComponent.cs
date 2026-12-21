using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PlanarReflectionComponentData")]
	public class PlanarReflectionComponent : VisualEnvironmentComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "PlanarReflectionComponent";

		public PlanarReflectionComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

