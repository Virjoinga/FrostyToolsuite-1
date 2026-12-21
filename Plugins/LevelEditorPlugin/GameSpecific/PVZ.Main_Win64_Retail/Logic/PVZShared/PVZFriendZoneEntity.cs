using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PVZFriendZoneEntityData")]
	public class PVZFriendZoneEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZFriendZone";

		public PVZFriendZoneEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

