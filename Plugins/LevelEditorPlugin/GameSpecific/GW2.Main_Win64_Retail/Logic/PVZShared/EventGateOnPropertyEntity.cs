using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "EventGateOnPropertyEntityData")]
	public class EventGateOnPropertyEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "EventGateOnProperty";
		public override dynamic Realm => Data.Realm;

		public EventGateOnPropertyEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

