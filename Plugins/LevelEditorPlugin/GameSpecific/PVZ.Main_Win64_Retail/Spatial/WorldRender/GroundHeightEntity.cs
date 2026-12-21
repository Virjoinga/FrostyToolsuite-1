using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "GroundHeightEntityData")]
	public class GroundHeightEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public GroundHeightEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

