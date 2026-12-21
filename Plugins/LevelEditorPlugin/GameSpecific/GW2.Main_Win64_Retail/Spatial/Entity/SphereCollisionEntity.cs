using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SphereCollisionEntityData")]
	public class SphereCollisionEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public SphereCollisionEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

