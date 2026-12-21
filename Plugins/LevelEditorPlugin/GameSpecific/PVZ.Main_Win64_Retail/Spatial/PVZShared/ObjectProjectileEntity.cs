using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "ObjectProjectileEntityData")]
	public class ObjectProjectileEntity : GhostedProjectileEntity
	{
		public new dynamic Data => data;

		public ObjectProjectileEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

