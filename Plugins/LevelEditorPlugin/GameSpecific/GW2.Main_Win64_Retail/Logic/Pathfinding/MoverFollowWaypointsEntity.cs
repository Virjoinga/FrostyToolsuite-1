using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "MoverFollowWaypointsEntityData")]
	public class MoverFollowWaypointsEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "MoverFollowWaypoints";

		public MoverFollowWaypointsEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

