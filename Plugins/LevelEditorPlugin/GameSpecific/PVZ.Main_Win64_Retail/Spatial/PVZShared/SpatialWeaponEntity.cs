using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SpatialWeaponEntityData")]
	public class SpatialWeaponEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public SpatialWeaponEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

