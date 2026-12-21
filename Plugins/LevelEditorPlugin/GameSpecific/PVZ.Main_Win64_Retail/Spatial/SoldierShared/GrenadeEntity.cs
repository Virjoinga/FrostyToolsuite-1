using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "GrenadeEntityData")]
	public class GrenadeEntity : GhostedProjectileEntity
	{
		public new dynamic Data => data;

		public GrenadeEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

