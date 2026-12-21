using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZAnimatedWaypointFollowerEntityData")]
	public class PVZAnimatedWaypointFollowerEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZAnimatedWaypointFollower";
		public override dynamic Realm => Data.Realm;

		public PVZAnimatedWaypointFollowerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

