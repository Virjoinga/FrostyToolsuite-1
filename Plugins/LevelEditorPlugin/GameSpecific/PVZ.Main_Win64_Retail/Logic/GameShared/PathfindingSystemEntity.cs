using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PathfindingSystemEntityData")]
	public class PathfindingSystemEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PathfindingSystem";

		public PathfindingSystemEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

