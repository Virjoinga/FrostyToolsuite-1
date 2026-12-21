using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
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

