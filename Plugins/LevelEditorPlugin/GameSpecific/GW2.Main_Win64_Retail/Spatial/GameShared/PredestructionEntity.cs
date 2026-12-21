using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PredestructionEntityData")]
	public class PredestructionEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public PredestructionEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

