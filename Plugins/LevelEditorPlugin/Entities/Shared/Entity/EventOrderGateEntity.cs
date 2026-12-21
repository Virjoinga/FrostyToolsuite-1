using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true)]
	[EntityBinding(DataType = "EventOrderGateEntityData")]
	public class EventOrderGateEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "EventOrderGate";
		public override dynamic Realm => Data.Realm;

		public EventOrderGateEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
