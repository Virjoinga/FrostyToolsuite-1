using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "MorphEntityData")]
	public class MorphEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public MorphEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

