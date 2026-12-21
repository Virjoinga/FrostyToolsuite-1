using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "MedicBagHealingSphereEntityData")]
	public class MedicBagHealingSphereEntity : ExplosionPackEntity
	{
		public new dynamic Data => data;

		public MedicBagHealingSphereEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

