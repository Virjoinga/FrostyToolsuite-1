using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ObstacleComponentData")]
	public class ObstacleComponent : GameComponent
	{
		public new dynamic Data => data;
		public override string DisplayName => "ObstacleComponent";

		public ObstacleComponent(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

