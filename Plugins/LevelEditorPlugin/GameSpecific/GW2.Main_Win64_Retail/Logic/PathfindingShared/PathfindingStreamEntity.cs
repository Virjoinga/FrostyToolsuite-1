using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PathfindingStreamEntityData")]
	public class PathfindingStreamEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PathfindingStream";

		public PathfindingStreamEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

