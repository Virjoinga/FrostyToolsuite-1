using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "MissileEntityData")]
	public class MissileEntity : GhostedProjectileEntity
	{
		public new dynamic Data => data;

		public MissileEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

