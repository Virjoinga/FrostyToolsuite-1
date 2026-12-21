using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "LocalLightEntityData")]
	public class LocalLightEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public LocalLightEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

