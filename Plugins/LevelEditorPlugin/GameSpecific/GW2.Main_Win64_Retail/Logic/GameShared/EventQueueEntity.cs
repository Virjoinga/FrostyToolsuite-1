using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "EventQueueEntityData")]
	public class EventQueueEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "EventQueue";
		public override dynamic Realm => Data.Realm;

		public EventQueueEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

