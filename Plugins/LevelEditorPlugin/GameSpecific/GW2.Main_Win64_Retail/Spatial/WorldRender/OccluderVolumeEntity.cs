using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "OccluderVolumeEntityData")]
	public class OccluderVolumeEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public OccluderVolumeEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

