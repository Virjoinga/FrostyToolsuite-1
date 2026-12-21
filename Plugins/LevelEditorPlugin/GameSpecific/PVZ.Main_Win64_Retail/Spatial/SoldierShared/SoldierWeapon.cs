using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SoldierWeaponData")]
	public class SoldierWeapon : WeaponEntity
	{
		public new dynamic Data => data;

		public SoldierWeapon(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

