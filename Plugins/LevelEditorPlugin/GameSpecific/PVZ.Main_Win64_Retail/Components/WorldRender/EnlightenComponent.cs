using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "EnlightenComponentData")]
	public class EnlightenComponent : VisualEnvironmentComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "EnlightenComponent";

		public EnlightenComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

