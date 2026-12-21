using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "StateEventGateEntityData")]
	public class StateEventGateEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "StateEventGate";

		public StateEventGateEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

