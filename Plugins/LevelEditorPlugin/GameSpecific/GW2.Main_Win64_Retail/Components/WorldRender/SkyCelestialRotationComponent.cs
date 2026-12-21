using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SkyCelestialRotationComponentData")]
	public class SkyCelestialRotationComponent : VisualEnvironmentComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "SkyCelestialRotationComponent";

		public SkyCelestialRotationComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

