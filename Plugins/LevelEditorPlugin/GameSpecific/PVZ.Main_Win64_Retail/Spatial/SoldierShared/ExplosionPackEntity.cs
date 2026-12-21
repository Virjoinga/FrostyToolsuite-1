using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ExplosionPackEntityData")]
	public class ExplosionPackEntity : GhostedProjectileEntity
	{
		public new dynamic Data => data;

		public ExplosionPackEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

