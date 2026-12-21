using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "SunHealGrenadeEntityData")]
	public class SunHealGrenadeEntity : GrenadeEntity
	{
		public new dynamic Data => data;

		public SunHealGrenadeEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

