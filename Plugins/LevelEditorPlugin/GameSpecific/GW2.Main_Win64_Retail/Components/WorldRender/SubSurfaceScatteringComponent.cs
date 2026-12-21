using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SubSurfaceScatteringComponentData")]
	public class SubSurfaceScatteringComponent : VisualEnvironmentComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "SubSurfaceScatteringComponent";

		public SubSurfaceScatteringComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

