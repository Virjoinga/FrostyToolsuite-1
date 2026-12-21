using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ExplosionEntityData")]
	public class ExplosionEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public ExplosionEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

