using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ConsoleCommandTriggerEntityData")]
	public class ConsoleCommandTriggerEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ConsoleCommandTrigger";
		public override dynamic Realm => Data.Realm;

		public ConsoleCommandTriggerEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

