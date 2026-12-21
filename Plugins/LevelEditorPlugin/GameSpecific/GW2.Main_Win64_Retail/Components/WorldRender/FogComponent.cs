using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "FogComponentData")]
	public class FogComponent : VisualEnvironmentComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "FogComponent";

		public FogComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

