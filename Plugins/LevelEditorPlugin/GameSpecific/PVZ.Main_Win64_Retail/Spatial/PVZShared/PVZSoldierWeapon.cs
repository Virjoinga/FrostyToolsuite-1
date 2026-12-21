using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PVZSoldierWeaponData")]
	public class PVZSoldierWeapon : SoldierWeapon
	{
		public new dynamic Data => data;

		public PVZSoldierWeapon(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

