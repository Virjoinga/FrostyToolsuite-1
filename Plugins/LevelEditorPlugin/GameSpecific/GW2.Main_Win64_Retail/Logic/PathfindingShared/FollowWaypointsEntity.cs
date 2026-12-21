using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "FollowWaypointsEntityData")]
	public class FollowWaypointsEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "FollowWaypoints";

		public FollowWaypointsEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

