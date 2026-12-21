using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SkyComponentData")]
	public class SkyComponent : VisualEnvironmentComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "SkyComponent";

		public SkyComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

