using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "WeaponUnlockPickupEntityData")]
	public class WeaponUnlockPickupEntity : PickupEntity
	{
		public new dynamic Data => data;

		public WeaponUnlockPickupEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

