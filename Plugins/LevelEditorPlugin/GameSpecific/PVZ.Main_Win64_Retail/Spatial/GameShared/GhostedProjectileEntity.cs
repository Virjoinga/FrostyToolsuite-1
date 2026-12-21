using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "GhostedProjectileEntityData")]
	public class GhostedProjectileEntity : MeshProjectileEntity
	{
		public new dynamic Data => data;

		public GhostedProjectileEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

