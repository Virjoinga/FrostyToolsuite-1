using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PVZUIMarkerEntityData")]
	public class PVZUIMarkerEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public PVZUIMarkerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

