using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SupplySphereEntityData")]
	public class SupplySphereEntity : ExplosionPackEntity
	{
		public new dynamic Data => data;

		public SupplySphereEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

