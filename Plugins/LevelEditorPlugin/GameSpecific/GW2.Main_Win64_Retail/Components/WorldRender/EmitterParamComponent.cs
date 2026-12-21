using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "EmitterParamComponentData")]
	public class EmitterParamComponent : VisualEnvironmentComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "EmitterParamComponent";

		public EmitterParamComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

