using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZCharacterWeaponData")]
	public class PVZCharacterWeapon : WeaponEntity
	{
		public new dynamic Data => data;

		public PVZCharacterWeapon(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

