using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "VehicleProjectileEntityData")]
	public class VehicleProjectileEntity : ProjectileEntity
	{
		public new dynamic Data => data;

		public VehicleProjectileEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

