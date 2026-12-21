using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "LensFlareEntityData")]
	public class LensFlareEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public LensFlareEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

