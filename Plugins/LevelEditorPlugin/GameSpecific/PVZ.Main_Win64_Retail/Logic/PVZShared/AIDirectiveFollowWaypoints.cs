using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "AIDirectiveFollowWaypointsData")]
	public class AIDirectiveFollowWaypoints : AIDirective
	{
		public new dynamic Data => data;
		public override string DisplayName => "AIDirectiveFollowWaypoints";

		public AIDirectiveFollowWaypoints(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

