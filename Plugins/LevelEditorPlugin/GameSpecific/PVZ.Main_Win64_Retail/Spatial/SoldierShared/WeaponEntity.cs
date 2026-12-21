using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "WeaponEntityData")]
	public class WeaponEntity : GameComponentEntity
	{
		public new dynamic Data => data;

		public WeaponEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

