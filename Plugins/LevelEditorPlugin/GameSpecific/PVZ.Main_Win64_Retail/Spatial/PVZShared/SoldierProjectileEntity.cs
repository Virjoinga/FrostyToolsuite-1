using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SoldierProjectileEntityData")]
	public class SoldierProjectileEntity : GhostedProjectileEntity
	{
		public new dynamic Data => data;

		public SoldierProjectileEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

