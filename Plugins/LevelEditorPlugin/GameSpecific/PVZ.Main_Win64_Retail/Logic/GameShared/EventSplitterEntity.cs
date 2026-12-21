using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "EventSplitterEntityData")]
	public class EventSplitterEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "EventSplitter";
		public override dynamic Realm => Data.Realm;

		public EventSplitterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

