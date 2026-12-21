using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZAnimatedWaypointEntityData")]
	public class PVZAnimatedWaypointEntity : SpatialEntity
	{
		public new dynamic Data => data;
		public override dynamic Realm => Data.Realm;

		public PVZAnimatedWaypointEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

