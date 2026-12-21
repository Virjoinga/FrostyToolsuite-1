using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "EventMemoryEntityData")]
	public class EventMemoryEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "EventMemory";
		public override dynamic Realm => Data.Realm;

		public EventMemoryEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

