using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "OccluderPlaneEntityData")]
	public class OccluderPlaneEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public OccluderPlaneEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

