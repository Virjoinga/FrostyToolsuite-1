using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "IndoorAreaTriggerEntityData")]
	public class IndoorAreaTriggerEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public IndoorAreaTriggerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

