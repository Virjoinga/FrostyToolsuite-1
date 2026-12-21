using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "DirectionHintEntityData")]
	public class DirectionHintEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public DirectionHintEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

