using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "AreaTriggerEntityData")]
	public class AreaTriggerEntity : TriggerEntity
	{
		public new dynamic Data => data;

		public AreaTriggerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

