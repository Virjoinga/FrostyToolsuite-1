using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "LocalPlanarReflectionEntityData")]
	public class LocalPlanarReflectionEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public LocalPlanarReflectionEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

