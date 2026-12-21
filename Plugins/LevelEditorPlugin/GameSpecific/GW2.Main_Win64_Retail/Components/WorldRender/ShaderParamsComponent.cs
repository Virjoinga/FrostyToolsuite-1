using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ShaderParamsComponentData")]
	public class ShaderParamsComponent : VisualEnvironmentComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ShaderParamsComponent";

		public ShaderParamsComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

