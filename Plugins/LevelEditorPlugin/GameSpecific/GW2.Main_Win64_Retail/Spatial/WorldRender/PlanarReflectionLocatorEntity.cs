using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PlanarReflectionLocatorEntityData")]
	public class PlanarReflectionLocatorEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public PlanarReflectionLocatorEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

