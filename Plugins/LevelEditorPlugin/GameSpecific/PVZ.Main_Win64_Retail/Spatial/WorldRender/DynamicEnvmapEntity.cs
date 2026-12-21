using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "DynamicEnvmapEntityData")]
	public class DynamicEnvmapEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public DynamicEnvmapEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

