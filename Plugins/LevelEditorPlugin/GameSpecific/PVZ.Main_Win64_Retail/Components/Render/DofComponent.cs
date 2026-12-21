using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "DofComponentData")]
	public class DofComponent : VisualEnvironmentComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "DofComponent";

		public DofComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

