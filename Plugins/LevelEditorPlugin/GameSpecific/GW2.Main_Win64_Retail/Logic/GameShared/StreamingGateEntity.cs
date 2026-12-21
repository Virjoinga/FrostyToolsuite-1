using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "StreamingGateEntityData")]
	public class StreamingGateEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "StreamingGate";

		public StreamingGateEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

