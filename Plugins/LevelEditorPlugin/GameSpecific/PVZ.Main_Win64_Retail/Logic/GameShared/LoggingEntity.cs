using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "LoggingEntityData")]
	public class LoggingEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Logging";
		public override dynamic Realm => Data.Realm;

		public LoggingEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

