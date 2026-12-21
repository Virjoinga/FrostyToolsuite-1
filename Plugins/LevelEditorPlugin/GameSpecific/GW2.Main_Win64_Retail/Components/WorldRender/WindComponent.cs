using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "WindComponentData")]
	public class WindComponent : VisualEnvironmentComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "WindComponent";

		public WindComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

