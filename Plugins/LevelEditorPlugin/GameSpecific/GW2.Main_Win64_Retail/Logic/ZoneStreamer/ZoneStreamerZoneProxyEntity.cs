using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ZoneStreamerZoneProxyEntityData")]
	public class ZoneStreamerZoneProxyEntity : ZoneStreamerLogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ZoneStreamerZoneProxy";
		public override dynamic Realm => Data.Realm;

		public ZoneStreamerZoneProxyEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

