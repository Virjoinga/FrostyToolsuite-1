using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ShadowControlComponentData")]
	public class ShadowControlComponent : VisualEnvironmentComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ShadowControlComponent";

		public ShadowControlComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

