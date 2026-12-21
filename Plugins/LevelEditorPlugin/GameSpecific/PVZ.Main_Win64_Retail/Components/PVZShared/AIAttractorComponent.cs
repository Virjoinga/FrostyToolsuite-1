using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "AIAttractorComponentData")]
	public class AIAttractorComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "AIAttractorComponent";

		public AIAttractorComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

