using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "DynamicAOComponentData")]
	public class DynamicAOComponent : VisualEnvironmentComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "DynamicAOComponent";

		public DynamicAOComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

