using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "OBBCollisionEntityData")]
	public class OBBCollisionEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public OBBCollisionEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

