using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "OccluderMeshEntityData")]
	public class OccluderMeshEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public OccluderMeshEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

