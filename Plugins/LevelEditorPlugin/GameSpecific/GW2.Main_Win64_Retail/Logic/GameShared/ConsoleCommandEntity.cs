using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ConsoleCommandEntityData")]
	public class ConsoleCommandEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ConsoleCommand";
		public override dynamic Realm => Data.Realm;

		public ConsoleCommandEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

