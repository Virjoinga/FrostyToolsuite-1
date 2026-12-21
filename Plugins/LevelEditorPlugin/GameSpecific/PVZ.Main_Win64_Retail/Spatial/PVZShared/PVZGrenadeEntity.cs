using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PVZGrenadeEntityData")]
	public class PVZGrenadeEntity : GrenadeEntity
	{
		public new dynamic Data => data;

		public PVZGrenadeEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

