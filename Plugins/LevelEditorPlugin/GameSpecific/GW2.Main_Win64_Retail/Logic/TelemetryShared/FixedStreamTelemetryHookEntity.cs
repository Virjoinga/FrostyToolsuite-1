using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "FixedStreamTelemetryHookEntityData")]
	public class FixedStreamTelemetryHookEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "FixedStreamTelemetryHook";
		public override dynamic Realm => Data.Realm;

		public FixedStreamTelemetryHookEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

