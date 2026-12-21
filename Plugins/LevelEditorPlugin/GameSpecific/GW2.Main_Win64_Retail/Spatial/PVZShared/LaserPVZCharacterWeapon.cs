using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "LaserPVZCharacterWeaponData")]
	public class LaserPVZCharacterWeapon : PVZCharacterWeapon
	{
		public new dynamic Data => data;

		public LaserPVZCharacterWeapon(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

