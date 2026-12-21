using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "EmitterParamGlobalComponentData")]
	public class EmitterParamGlobalComponent : VisualEnvironmentComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "EmitterParamGlobalComponent";

		public EmitterParamGlobalComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

