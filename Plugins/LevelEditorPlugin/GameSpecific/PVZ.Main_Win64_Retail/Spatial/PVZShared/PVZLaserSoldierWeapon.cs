using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PVZLaserSoldierWeaponData")]
	public class PVZLaserSoldierWeapon : PVZSoldierWeapon
	{
		public new dynamic Data => data;

		public PVZLaserSoldierWeapon(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

