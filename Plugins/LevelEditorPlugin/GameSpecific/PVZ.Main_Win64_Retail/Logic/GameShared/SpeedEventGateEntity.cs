using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SpeedEventGateEntityData")]
	public class SpeedEventGateEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SpeedEventGate";

		public SpeedEventGateEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

