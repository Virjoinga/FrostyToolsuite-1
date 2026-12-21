using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "TicketCounterEntityData")]
	public class TicketCounterEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "TicketCounter";

		public TicketCounterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

