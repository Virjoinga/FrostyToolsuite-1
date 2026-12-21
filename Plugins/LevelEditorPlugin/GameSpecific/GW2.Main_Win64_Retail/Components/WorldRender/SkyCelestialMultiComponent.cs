using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SkyCelestialMultiComponentData")]
	public class SkyCelestialMultiComponent : VisualEnvironmentComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "SkyCelestialMultiComponent";

		public SkyCelestialMultiComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

