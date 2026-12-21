using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "RoadieSprintComponentData")]
	public class RoadieSprintComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "RoadieSprintComponent";

		public RoadieSprintComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

