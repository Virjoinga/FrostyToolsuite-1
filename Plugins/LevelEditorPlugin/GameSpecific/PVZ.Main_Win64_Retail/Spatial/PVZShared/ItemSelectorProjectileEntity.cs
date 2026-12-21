using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ItemSelectorProjectileEntityData")]
	public class ItemSelectorProjectileEntity : ExplosionPackEntity
	{
		public new dynamic Data => data;

		public ItemSelectorProjectileEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

