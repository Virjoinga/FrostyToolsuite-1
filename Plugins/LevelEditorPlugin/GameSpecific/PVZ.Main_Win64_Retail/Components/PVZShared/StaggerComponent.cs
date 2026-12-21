using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "StaggerComponentData")]
	public class StaggerComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "StaggerComponent";

		public StaggerComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

