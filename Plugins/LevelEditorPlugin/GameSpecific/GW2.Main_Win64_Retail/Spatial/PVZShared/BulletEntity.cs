using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "BulletEntityData")]
	public class BulletEntity : MeshProjectileEntity
	{
		public new dynamic Data => data;

		public BulletEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

