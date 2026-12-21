using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ColorCorrectionComponentData")]
	public class ColorCorrectionComponent : VisualEnvironmentComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ColorCorrectionComponent";

		public ColorCorrectionComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

