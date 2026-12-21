using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SphereBulletEntityData")]
	public class SphereBulletEntity : BulletEntity
	{
		public new dynamic Data => data;

		public SphereBulletEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

