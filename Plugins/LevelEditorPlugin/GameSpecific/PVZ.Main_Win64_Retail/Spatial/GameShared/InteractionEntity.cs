using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "InteractionEntityData")]
	public class InteractionEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public InteractionEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

