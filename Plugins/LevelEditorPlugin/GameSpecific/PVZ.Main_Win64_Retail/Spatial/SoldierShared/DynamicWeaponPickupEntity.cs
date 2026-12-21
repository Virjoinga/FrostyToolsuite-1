using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "DynamicWeaponPickupEntityData")]
	public class DynamicWeaponPickupEntity : PickupEntity
	{
		public new dynamic Data => data;

		public DynamicWeaponPickupEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

