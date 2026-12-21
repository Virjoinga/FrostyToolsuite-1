using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "TelemetryHookEntityData")]
	public class TelemetryHookEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "TelemetryHook";
		public override dynamic Realm => Data.Realm;

		public TelemetryHookEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

