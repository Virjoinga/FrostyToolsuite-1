using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "GlobalEventEntityData")]
	public class GlobalEventEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "GlobalEvent";
		public override dynamic Realm => Data.Realm;

		public GlobalEventEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

