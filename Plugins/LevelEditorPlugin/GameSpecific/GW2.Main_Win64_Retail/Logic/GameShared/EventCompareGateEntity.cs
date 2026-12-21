using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "EventCompareGateEntityData")]
	public class EventCompareGateEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "EventCompareGate";
		public override dynamic Realm => Data.Realm;

		public EventCompareGateEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

