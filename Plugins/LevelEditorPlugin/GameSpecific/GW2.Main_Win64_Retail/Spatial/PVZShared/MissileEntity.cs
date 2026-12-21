using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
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

