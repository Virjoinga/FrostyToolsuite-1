using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PathfindingSystemEntityData")]
	public class PathfindingSystemEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PathfindingSystem";
		public override dynamic Realm => Data.Realm;

		public PathfindingSystemEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

