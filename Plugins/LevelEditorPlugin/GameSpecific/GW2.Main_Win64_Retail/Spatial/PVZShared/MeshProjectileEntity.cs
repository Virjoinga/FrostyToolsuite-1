using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "MeshProjectileEntityData")]
	public class MeshProjectileEntity : ProjectileEntity
	{
		public new dynamic Data => data;

		public MeshProjectileEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

