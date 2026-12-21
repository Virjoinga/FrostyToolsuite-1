using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "TransactionalTelemetryHookEntityData")]
	public class TransactionalTelemetryHookEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "TransactionalTelemetryHook";
		public override dynamic Realm => Data.Realm;

		public TransactionalTelemetryHookEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

