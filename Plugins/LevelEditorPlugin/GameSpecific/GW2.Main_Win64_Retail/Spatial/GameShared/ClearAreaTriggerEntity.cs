using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ClearAreaTriggerEntityData")]
	public class ClearAreaTriggerEntity : TriggerEntity
	{
		public new dynamic Data => data;

		public ClearAreaTriggerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

