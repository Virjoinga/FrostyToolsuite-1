using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ObstacleControllerEntityData")]
	public class ObstacleControllerEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ObstacleController";

		public ObstacleControllerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

