using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SkyCelestialSingleComponentData")]
	public class SkyCelestialSingleComponent : VisualEnvironmentComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "SkyCelestialSingleComponent";

		public SkyCelestialSingleComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

