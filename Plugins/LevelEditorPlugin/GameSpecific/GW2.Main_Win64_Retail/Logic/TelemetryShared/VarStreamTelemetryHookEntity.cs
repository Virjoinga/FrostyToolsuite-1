using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "VarStreamTelemetryHookEntityData")]
	public class VarStreamTelemetryHookEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "VarStreamTelemetryHook";
		public override dynamic Realm => Data.Realm;

		public VarStreamTelemetryHookEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

