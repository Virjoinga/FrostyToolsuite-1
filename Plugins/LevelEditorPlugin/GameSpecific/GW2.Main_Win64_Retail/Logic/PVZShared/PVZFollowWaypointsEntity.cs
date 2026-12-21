using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZFollowWaypointsEntityData")]
	public class PVZFollowWaypointsEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZFollowWaypoints";

		public PVZFollowWaypointsEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

