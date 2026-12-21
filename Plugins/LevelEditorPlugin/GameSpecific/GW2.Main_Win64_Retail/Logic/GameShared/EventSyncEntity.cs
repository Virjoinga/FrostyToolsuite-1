using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "EventSyncEntityData")]
	public class EventSyncEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "EventSync";

		public EventSyncEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

