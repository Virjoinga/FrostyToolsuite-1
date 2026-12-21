using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SunFlareComponentData")]
	public class SunFlareComponent : VisualEnvironmentComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "SunFlareComponent";

		public SunFlareComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

