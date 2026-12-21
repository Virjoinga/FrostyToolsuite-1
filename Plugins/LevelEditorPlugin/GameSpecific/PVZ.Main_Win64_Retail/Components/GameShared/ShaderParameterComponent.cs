using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ShaderParameterComponentData")]
	public class ShaderParameterComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ShaderParameterComponent";

		public ShaderParameterComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

