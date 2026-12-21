using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "DecalEntityData")]
	public class DecalEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public DecalEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

