using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PVZGameInteractionEntityData")]
	public class PVZGameInteractionEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public PVZGameInteractionEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

