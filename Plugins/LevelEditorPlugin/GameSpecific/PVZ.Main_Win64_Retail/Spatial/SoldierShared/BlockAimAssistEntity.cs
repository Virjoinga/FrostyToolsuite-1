using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "BlockAimAssistEntityData")]
	public class BlockAimAssistEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public BlockAimAssistEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

