using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZCharacterProjectileEntityData")]
	public class PVZCharacterProjectileEntity : GhostedProjectileEntity
	{
		public new dynamic Data => data;

		public PVZCharacterProjectileEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

