using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "LensReflectionComponentData")]
	public class LensReflectionComponent : VisualEnvironmentComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "LensReflectionComponent";

		public LensReflectionComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

