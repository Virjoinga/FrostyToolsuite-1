using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ZoneStreamerNotificationEntityData")]
	public class ZoneStreamerNotificationEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ZoneStreamerNotification";

		public ZoneStreamerNotificationEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

