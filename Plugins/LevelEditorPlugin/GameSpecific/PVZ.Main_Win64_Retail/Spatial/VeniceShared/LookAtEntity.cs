using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "LookAtEntityData")]
	public class LookAtEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public LookAtEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

