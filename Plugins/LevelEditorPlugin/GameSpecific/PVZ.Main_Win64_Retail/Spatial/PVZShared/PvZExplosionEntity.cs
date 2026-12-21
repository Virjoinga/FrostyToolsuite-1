using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PvZExplosionEntityData")]
	public class PvZExplosionEntity : ExplosionEntity
	{
		public new dynamic Data => data;

		public PvZExplosionEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

