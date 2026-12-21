using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "CollisionTriggerEntityData")]
	public class CollisionTriggerEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public CollisionTriggerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

