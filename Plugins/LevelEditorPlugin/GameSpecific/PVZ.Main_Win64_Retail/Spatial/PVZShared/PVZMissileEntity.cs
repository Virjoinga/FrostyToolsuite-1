using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PVZMissileEntityData")]
	public class PVZMissileEntity : MissileEntity
	{
		public new dynamic Data => data;

		public PVZMissileEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

