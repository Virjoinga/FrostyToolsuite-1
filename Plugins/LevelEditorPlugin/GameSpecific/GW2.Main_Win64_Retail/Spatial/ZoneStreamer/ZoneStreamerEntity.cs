using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ZoneStreamerEntityData")]
	public class ZoneStreamerEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public ZoneStreamerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

