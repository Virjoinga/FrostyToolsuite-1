using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "VignetteComponentData")]
	public class VignetteComponent : VisualEnvironmentComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "VignetteComponent";

		public VignetteComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

